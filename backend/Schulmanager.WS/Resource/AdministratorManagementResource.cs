using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Schulmanager.Core.db;
using Schulmanager.Core.Entities;
using Schulmanager.Core.Models;
using Schulmanager.WS.Methods;
using Schulmanager.WS.Services;

namespace Schulmanager.WS.Resource;

public static class AdministratorManagementResource
{
    // Notenschluss fürs 1. und 2. Halbjahr bearbeiten
    public static async Task<IResult> ChangeSchoolyearDetails(
        [FromServices] IDbContextFactory<SchulmanagerDbContext> factory,
        [FromServices] ISystemClock systemClock,
        HttpContext context, ChangeSchoolyearDetailDto dto)
    {
        if (!(context.Items["User"] is UserInfoDto userObject && userObject.Role == UserRole.Admin))
        {
            return Results.Unauthorized();
        }

        try
        {
            await using var db = await factory.CreateDbContextAsync();

            var today = systemClock.Now;
            var nextSchoolyear = today.Month >= 8
                ? today.Year + 1 + "/" + (today.Year + 2).ToString().Substring(2)
                : today.Year + "/" + (today.Year + 1).ToString().Substring(2);

            // Man darf nur das nächste Schuljahr bearbeiten.
            var schoolyear = await db.Schoolyear.Where(s => s.Description == nextSchoolyear)
                .FirstOrDefaultAsync();

            if (schoolyear == null)
                return Results.BadRequest("Das nächste Schuljahr wurde nicht in der Datenbank gefunden!");

            var schoolyearEndYear =
                int.Parse(nextSchoolyear.Substring(0, 2) + nextSchoolyear.Substring(nextSchoolyear.Length - 2));

            DateTime deadlineSemester1 = new DateTime(schoolyearEndYear, 2, 15);
            DateTime deadlineSemester2 = new DateTime(schoolyearEndYear, 7, 15);
            if (dto.GradingDeadlineSemester1 is not null)
            {
                deadlineSemester1 = dto.GradingDeadlineSemester1.Value;
            }

            if (dto.GradingDeadlineSemester2 is not null)
            {
                deadlineSemester2 = dto.GradingDeadlineSemester2.Value;
            }

            // Normalerweise im Februar und Juli -> Bei 2025/26 immer in 2026
            if (deadlineSemester1.Year != schoolyearEndYear || deadlineSemester2.Year != schoolyearEndYear)
                return Results.BadRequest("Der Notenschluss kann nur in " + schoolyearEndYear + " sein!");

            var nextSchoolYearBegin = new DateTime(schoolyearEndYear, 8, 1);
            if (deadlineSemester1 >= nextSchoolYearBegin || deadlineSemester2 >= nextSchoolYearBegin)
            {
                return Results.BadRequest("Der Notenschluss muss im aktuellen Schuljahr stattfinden!");
            }

            if (deadlineSemester1 >= deadlineSemester2)
                return Results.BadRequest("Der Notenschluss des 1. Halbjahrs muss vor dem des 2. Halbjahrs sein!");

            if ((deadlineSemester2 - deadlineSemester1).Days < 30)
            {
                return Results.BadRequest("Die Notenschlüsse müssen mindestens 30 Tage auseinander liegen!");
            }

            schoolyear.GradingDeadlineSemester1 = DateOnly.FromDateTime(deadlineSemester1);
            schoolyear.GradingDeadlineSemester2 = DateOnly.FromDateTime(deadlineSemester2);

            await db.SaveChangesAsync();
            return Results.NoContent();
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }

    // Schuljahr abfragen
    public static async Task<IResult> GetSchoolyearDetails(
        [FromServices] IDbContextFactory<SchulmanagerDbContext> factory, HttpContext context,
        string schoolyear) // Format 2025/26
    {
        if (!(context.Items["User"] is UserInfoDto userObject))
        {
            return Results.Unauthorized();
        }

        try
        {
            await using var db = await factory.CreateDbContextAsync();

            var schoolyearDto = await db.Schoolyear
                .AsNoTracking().Where(s => s.Description.Equals(schoolyear))
                .Select(s => new SchoolyearDto(new DateTime(s.GradingDeadlineSemester1, new TimeOnly()),
                    new DateTime(s.GradingDeadlineSemester2, new TimeOnly())))
                .FirstOrDefaultAsync();

            if (schoolyearDto is null) return Results.BadRequest("Ungültiges Schuljahr übergeben!");

            return Results.Ok(schoolyearDto);
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }

    public static async Task<IResult> ChangeTeacherExams(
        [FromServices] IDbContextFactory<SchulmanagerDbContext> factory,
        [FromServices] ISystemClock systemClock,
        HttpContext context, ChangeTeacherExamTemplateDto dto)
    {
        if (!(context.Items["User"] is UserInfoDto userObject && userObject.Role == UserRole.Admin))
        {
            return Results.Unauthorized();
        }

        try
        {
            await using var db = await factory.CreateDbContextAsync();

            if (dto.AmountMajorSemester1 < 0 || dto.AmountMajorSemester2 < 0 || dto.AmountMinorSemester1 < 0 ||
                dto.AmountMinorSemester2 < 0)
                return Results.BadRequest("Es können nicht weniger als 0 Prüfungen pro Halbjahr erstellt werden");

            if (dto.AmountMajorSemester1 > 4 || dto.AmountMajorSemester2 > 4 || dto.AmountMinorSemester1 > 4 ||
                dto.AmountMinorSemester2 > 4)
                return Results.BadRequest("Es dürfen maximal 4 Prüfungen pro Prüfungsart pro Halbjahr erstellt werden");

            // Man muss ein Schuljahr festlegen zu einer Prüfung.
            // Damit man beim Lehrer unterscheiden kann zwischen nicht konkretisierten Prüfungen des aktuellen Jahres (anzeigen)
            // und des nächsten Jahres (nicht anzeigen)

            // Man darf nur das nächste Schuljahr bearbeiten.
            var schoolyearIdResponse = await MiscellaneousMethods.GetNextSchoolyearId(db, systemClock);

            if (schoolyearIdResponse is null)
                return Results.BadRequest("Das Schuljahr wurde nicht in der Datenbank gefunden!");

            var schoolyearId = (int)schoolyearIdResponse;

            var classResult = await db.Class
                .AsNoTracking()
                .Where(i => i.Name == dto.ClassName)
                .Select(i => new Tuple<int,string>(i.ClassId, i.Name))
                .FirstOrDefaultAsync();

            if (classResult is null)
                return Results.BadRequest("Die Klasse wurde nicht gefunden");

            var classesResult = await GetClassesOfNextYear(factory, systemClock, context);
            if (classesResult is Microsoft.AspNetCore.Http.HttpResults.Ok<List<ClassDto>> classesNextSchoolyear)
            {
                if (classesNextSchoolyear.Value!.All(c => c.Name != dto.ClassName))
                {
                    return Results.BadRequest("Die Klasse gibt es nicht im nächsten Schuljahr!");
                }
            }
            else
            {
                return classesResult;
            }

            var subjectId = await db.Subject
                .AsNoTracking()
                .Where(i => i.Abbreviation == dto.SubjectAbbreviation)
                .Select(i => i.SubjectId)
                .FirstOrDefaultAsync();

            if (subjectId == 0)
                return Results.BadRequest("Das Fach wurde nicht gefunden");
            
            var subjectsResult = await GetNextYearSubjectsPerClass(factory, systemClock, context, dto.ClassName);
            if (subjectsResult is Microsoft.AspNetCore.Http.HttpResults.Ok<List<SubjectDto>> subjectsNextSchoolyear)
            {
                if (subjectsNextSchoolyear.Value!.All(s => s.Abbreviation != dto.SubjectAbbreviation))
                {
                    return Results.BadRequest("Das Fach gibt es für diese Klasse nicht im nächsten Schuljahr!");
                }
            }
            else
            {
                return subjectsResult;
            }

            var teacherId = await db.Teacher
                .AsNoTracking()
                .Where(i => i.Abbreviation == dto.TeacherAbbreviation)
                .Select(i => i.TeacherId)
                .FirstOrDefaultAsync();

            if (teacherId == 0)
                return Results.BadRequest("Der Lehrer wurde nicht gefunden");

            await MiscellaneousMethods.CreateAmountTeacherExams(db, dto.AmountMajorSemester1, TestType.SA,
                Semester.Halbjahr1,
                subjectId, classResult.Item1, teacherId, schoolyearId);
            await MiscellaneousMethods.CreateAmountTeacherExams(db, dto.AmountMajorSemester2, TestType.SA,
                Semester.Halbjahr2,
                subjectId, classResult.Item1, teacherId, schoolyearId);
            await MiscellaneousMethods.CreateAmountTeacherExams(db, dto.AmountMinorSemester1, TestType.KA,
                Semester.Halbjahr1,
                subjectId, classResult.Item1, teacherId, schoolyearId);
            await MiscellaneousMethods.CreateAmountTeacherExams(db, dto.AmountMinorSemester2, TestType.KA,
                Semester.Halbjahr2,
                subjectId, classResult.Item1, teacherId, schoolyearId);

            await db.SaveChangesAsync();
            return Results.NoContent();
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }

    public static async Task<IResult> GetTeachers([FromServices] IDbContextFactory<SchulmanagerDbContext> factory,
        HttpContext context)
    {
        if (!(context.Items["User"] is UserInfoDto userObject && userObject.Role == UserRole.Admin))
        {
            return Results.Unauthorized();
        }

        try
        {
            await using var db = await factory.CreateDbContextAsync();

            var teachers = await db.Teacher
                .AsNoTracking()
                .Select(t => new TeacherDto(t.Abbreviation, t.User.FirstName, t.User.LastName))
                .ToListAsync();

            return Results.Ok(teachers);
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }

    public static async Task<IResult> GetCreatedExams([FromServices] IDbContextFactory<SchulmanagerDbContext> factory,
        [FromServices] ISystemClock systemClock,
        HttpContext context, string className, string subjectAbbreviation, string teacherAbbreviation)
    {
        if (!(context.Items["User"] is UserInfoDto userObject && userObject.Role == UserRole.Admin))
        {
            return Results.Unauthorized();
        }

        try
        {
            await using var db = await factory.CreateDbContextAsync();

            var schoolyearIdResponse = await MiscellaneousMethods.GetNextSchoolyearId(db, systemClock);

            if (schoolyearIdResponse is null)
                return Results.BadRequest("Das Schuljahr wurde nicht in der Datenbank gefunden!");

            var schoolyearId = (int)schoolyearIdResponse;

            var exams = await db.Test
                .AsNoTracking()
                .Where(e => e.SchoolyearId == schoolyearId
                            && e.Class.Name == className && e.Subject.Abbreviation == subjectAbbreviation
                            && e.Teacher.Abbreviation == teacherAbbreviation)
                .Select(e => new Tuple<TestType, Semester>(e.Type, e.Semester))
                .ToListAsync();

            var countMajorSem1 = exams.Count(e => e is { Item1: TestType.SA, Item2: Semester.Halbjahr1 });
            var countMajorSem2 = exams.Count(e => e is { Item1: TestType.SA, Item2: Semester.Halbjahr2 });
            var countMinorSem1 = exams.Count(e => e is { Item1: TestType.KA, Item2: Semester.Halbjahr1 });
            var countMinorSem2 = exams.Count(e => e is { Item1: TestType.KA, Item2: Semester.Halbjahr2 });

            return Results.Ok(new TestsCreatedDto(countMajorSem1, countMajorSem2, countMinorSem1, countMinorSem2));
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }

    // Klassen fürs nächste Jahr holen
    public static async Task<IResult> GetClassesOfNextYear(
        [FromServices] IDbContextFactory<SchulmanagerDbContext> factory,
        [FromServices] ISystemClock systemClock, HttpContext context)
    {
        try
        {
            if (!(context.Items["User"] is UserInfoDto userObject && userObject.Role == UserRole.Admin))
            {
                return Results.Unauthorized();
            }

            await using var db = await factory.CreateDbContextAsync();

            var nextSchoolyearBeginYear = MiscellaneousMethods.GetNextSchoolyearBegin(systemClock).Year;
            return await MiscellaneousMethods.GetClassesOfSchoolyear(db, nextSchoolyearBeginYear);
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }
    
    // Fächer des nächsten Jahres pro Klasse abfragen
    public static async Task<IResult> GetNextYearSubjectsPerClass([FromServices] IDbContextFactory<SchulmanagerDbContext> factory,
    [FromServices] ISystemClock systemClock, HttpContext context, string className)
    {
        if (!(context.Items["User"] is UserInfoDto userObject && userObject.Role == UserRole.Admin))
        {
            return Results.Unauthorized();
        }

        var schoolyearStr = MiscellaneousMethods.GetNextSchoolyear(systemClock);

        try
        {
            await using var db = await factory.CreateDbContextAsync();

            var subjects = await db.SubjectClass
                .Where(f => f.Class.Name == className && f.Schoolyear.Description == schoolyearStr)
                .OrderBy(f => f.Subject.Name)
                .Select(f => new SubjectDto(f.Subject.Name, f.Subject.Abbreviation))
                .ToListAsync();

            return subjects.Count == 0 ? Results.NotFound() : Results.Ok(subjects);
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }
}