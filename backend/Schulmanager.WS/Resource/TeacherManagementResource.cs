using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Schulmanager.Core.db;
using Schulmanager.Core.Entities;
using Schulmanager.Core.Models;
using Schulmanager.WS.Methods;
using Schulmanager.WS.Services;

namespace Schulmanager.WS.Resource;

public static class TeacherManagementResource
{
    // Prüfungen werden am Jahresanfang von der Verwaltung angelegt (Fach, Art, Klasse, Lehrer)
    // und anschließend von Lehrern konkretisiert (Raum, Datum, Von, Bis)

    // Klassen, in dene der Lehrer noch Prüfungen schreibt anzeigen
    public static async Task<IResult> GetTeacherTestClasses(
        [FromServices] IDbContextFactory<SchulmanagerDbContext> factory,
        [FromServices] ISystemClock systemClock,
        HttpContext context, string teacherAbbreviation, string? dateFrom)
    {
        if (!(context.Items["User"] is UserInfoDto userObject && userObject.Role == UserRole.Teacher))
        {
            return Results.Unauthorized();
        }

        try
        {
            await using var db = await factory.CreateDbContextAsync();

            var today = DateOnly.FromDateTime(systemClock.Now);
            var dateFromFilter = dateFrom is not null ? DateOnly.Parse(dateFrom) : today;
            var currentSchoolyear = MiscellaneousMethods.GetCurrentSchoolyear(systemClock);
            var currentSchoolyearBegin = new DateOnly(int.Parse(currentSchoolyear.Substring(0, 4)), 8, 1);

            if (dateFromFilter < currentSchoolyearBegin
                || dateFromFilter >= currentSchoolyearBegin.AddYears(1))
                return Results.BadRequest("Abfragedatum muss im aktuellen Schuljahr sein!");

            var schoolyear = await db.Schoolyear
                .Where(s => s.Description == currentSchoolyear)
                .FirstOrDefaultAsync();

            if (schoolyear is null)
                return Results.InternalServerError("Schuljahr wurde nicht in der Datenbank gefunden!");

            DateOnly deadlineSem1 = schoolyear.GradingDeadlineSemester1;
            DateOnly deadlineSem2 = schoolyear.GradingDeadlineSemester2;

            DateOnly gradingDeadline;
            Semester semesterOfTests;
            if (dateFromFilter > deadlineSem1)
            {
                gradingDeadline = deadlineSem2;
                semesterOfTests = Semester.Halbjahr2;
            }
            else
            {
                gradingDeadline = deadlineSem1;
                semesterOfTests = Semester.Halbjahr1;
            }

            var classes = await db.Class
                .AsNoTracking()
                .Where(c => c.Tests.Any(t =>
                    t.SchoolyearId == schoolyear.SchoolyearId
                    && (t.Date == null || t.Date <= gradingDeadline)
                    && (t.Semester == semesterOfTests
                        || (t.Semester == Semester.Halbjahr1 
                        && (t.Class.Students.Any(s => s.Grades.All(g => g.TestId != t.TestId))
                        || t.Grades.Any(g => g.Semester == Semester.Halbjahr2))))
                    && t.Teacher.Abbreviation == teacherAbbreviation))
                .Select(c => new ClassDto(c.Name))
                .ToListAsync();

            classes = MiscellaneousMethods.OrderClasses(classes);

            return Results.Ok(classes);
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }

    // Prüfungen eines Lehrers ab einem bestimmten Datum. Optional nach Klasse/Fach filterbar
    public static async Task<IResult> GetTeacherExamEntries(
        [FromServices] IDbContextFactory<SchulmanagerDbContext> factory, [FromServices] ISystemClock systemClock,
        HttpContext context,
        string teacherAbbreviation, string? dateFrom,
        string? dateTo, string? className, string? subjectName, int? limit)
    {
        if (!(context.Items["User"] is UserInfoDto userObject && userObject.Role == UserRole.Teacher))
        {
            return Results.Unauthorized();
        }

        try
        {
            await using var db = await factory.CreateDbContextAsync();

            DateOnly dateFromFilter;
            DateOnly dateToFilter = default;
            Semester semesterToFilter = Semester.Halbjahr1;

            DateTime now = systemClock.Now;
            var schoolyearToFilter = MiscellaneousMethods.GetCurrentSchoolyear(systemClock);
            var schoolyear = await db.Schoolyear
                .AsNoTracking()
                .Where(s => s.Description == schoolyearToFilter)
                .FirstOrDefaultAsync();

            if (schoolyear is null)
                return Results.InternalServerError("Das Schuljahr wurde nicht in der Datenbank gefunden!");

            if (DateOnly.FromDateTime(now) > schoolyear.GradingDeadlineSemester1)
            {
                semesterToFilter = Semester.Halbjahr2;
            }

            // Standardmäßig nur das aktuelle Halbjahr bis zum Notenschluss
            if (dateTo is null)
            {
                dateToFilter = DateOnly.FromDateTime(now) > schoolyear.GradingDeadlineSemester1
                    ? schoolyear.GradingDeadlineSemester2
                    : schoolyear.GradingDeadlineSemester1;
            }

            try
            {
                dateFromFilter = dateFrom is not null ? DateOnly.Parse(dateFrom) : DateOnly.FromDateTime(now);

                if (dateTo is not null)
                {
                    dateToFilter = DateOnly.Parse(dateTo);
                }
            }
            catch (Exception)
            {
                return Results.BadRequest("Ungültiges Datum übergeben!");
            }

            var query = db.Test
                .AsNoTracking()
                .Where(p => p.Teacher.Abbreviation == teacherAbbreviation
                            && p.SchoolyearId == schoolyear.SchoolyearId
                            && (p.Semester == semesterToFilter
                                && (p.Date == null ||
                                    p.Date >= dateFromFilter &&
                                    p.Date <= dateToFilter)
                                // Oder nicht alle Noten erfasst für die Prüfung => Noten für Nachschreiber erfassen
                                || (p.Semester == Semester.Halbjahr1
                                    && (p.Class.Students.Any(s => s.Grades.All(g => g.TestId != p.TestId))
                                        || p.Grades.Any(g => g.Semester == Semester.Halbjahr2)))));

            if (className != null)
            {
                query = query.Where(p => p.Class.Name == className);
            }

            if (subjectName != null)
            {
                query = query.Where(p => p.Subject.Abbreviation == subjectName);
            }

            var finalQuery = query.Select(p =>
                new TeacherExamDto(p.TestId, p.Date != null ? p.Date.Value.ToDateTime(new TimeOnly()) : null, p.Type,
                    p.Semester,
                    p.From != null ? p.From.Value.ToString("HH:mm") : null,
                    p.To != null ? p.To.Value.ToString("HH:mm") : null,
                    p.Subject.Abbreviation, p.Subject.Name,
                    p.Class.Name, p.Classroom != null ? p.Classroom.Number : null));

            var exams = await finalQuery.ToListAsync();

            // Sortieren: Neueste Prüfungen zuerst, Prüfungen ohne Datum ganz unten.
            // Innerhalb nach Klassenname und darin nach Typ KA/SA
            exams = exams
                .OrderByDescending(p => p.Date)
                .ThenByDescending(p => p.From)
                .ThenByDescending(p => p.To)
                .ThenBy(k => k.ClassName.StartsWith("bfs") ? 1 : k.ClassName.StartsWith("fs") ? 2 : 3)
                .ThenByDescending(k => int.Parse(Regex.Match(k.ClassName, @"\d+").Value))
                .ThenBy(k => k.ClassName.EndsWith("ik") ? 1 : k.ClassName.EndsWith("fi") ? 2 : 3)
                .ThenByDescending(p => p.Type)
                .ToList();

            if (limit != null)
            {
                exams = exams.Take(limit.Value).ToList();
            }

            return Results.Ok(exams);
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }

    // Schüler anzeigen, die für die Prüfung eine Note bekommen
    public static async Task<IResult> GetStudentsPerClass(
        [FromServices] IDbContextFactory<SchulmanagerDbContext> factory, HttpContext context,
        string className)
    {
        try
        {
            if (!(context.Items["User"] is UserInfoDto userObject && userObject.Role == UserRole.Teacher))
            {
                return Results.Unauthorized();
            }

            await using var db = await factory.CreateDbContextAsync();

            var classes = await db.Student
                .AsNoTracking()
                .Where(s => s.Class.Name == className)
                .OrderBy(s => s.User.LastName)
                .ThenBy(s => s.User.FirstName)
                .Select(s => new StudentDto(s.StudentId, s.User.FirstName, s.User.LastName))
                .ToListAsync();

            if (classes.Count == 0)
            {
                return Results.NotFound();
            }

            return Results.Ok(classes);
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }

    // Note pro Klasse pro Prüfung holen
    public static async Task<IResult> GetGradesPerExamPerClass(
        [FromServices] IDbContextFactory<SchulmanagerDbContext> factory, HttpContext context, int examId,
        string className
    )
    {
        if (!(context.Items["User"] is UserInfoDto userObject))
        {
            return Results.Unauthorized();
        }

        try
        {
            await using var db = await factory.CreateDbContextAsync();

            var classToSearch = await db.Class
                .AsNoTracking()
                .Where(c => c.Name == className).FirstOrDefaultAsync();

            if (classToSearch == null) return Results.BadRequest("Ungültiger Klassenname!");

            var gradeList = await db.Grade
                .Where(g => g.Test.Class.Name == className
                            && g.TestId == examId)
                .Select(g => new StudentGrade(g.StudentId, g.Result, g.Semester)).ToListAsync();

            return Results.Ok(gradeList);
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }

    // Halbjahr-Bezeichnungen erhalten
    public static Task<IResult> GetSemesters(HttpContext context)
    {
        if (!(context.Items["User"] is UserInfoDto userObject))
        {
            return Task.FromResult(Results.Unauthorized());
        }

        try
        {
            var semesters = Enum.GetNames(typeof(Semester));
            return Task.FromResult(Results.Ok(semesters));
        }
        catch (Exception e)
        {
            return Task.FromResult(Results.InternalServerError(e.Message));
        }
    }

    // Note für einen Schüler erfassen
    public static async Task<IResult> ChangeGradePerStudent(
        [FromServices] IDbContextFactory<SchulmanagerDbContext> factory, [FromServices] ISystemClock systemClock,
        HttpContext context,
        ChangeGradeStudentDto dto)
    {
        try
        {
            if (!(context.Items["User"] is UserInfoDto userObject && userObject.Role == UserRole.Teacher))
            {
                return Results.Unauthorized();
            }

            await using var db = await factory.CreateDbContextAsync();

            var test = await db.Test
                .AsNoTracking()
                .Include(i => i.Grades)
                .Where(t => t.TestId == dto.ExamId).FirstOrDefaultAsync();

            if (test == null) return Results.BadRequest("Ungültige TestId!");

            DateTime now = systemClock.Now;
            int currentYear = now.Year;
            int schoolYearStart = now.Month >= 8 ? currentYear : currentYear - 1;
            var startOfSchoolYear = new DateOnly(schoolYearStart, 8, 1);
            DateOnly deadlineSemester2;
            DateOnly gradingDeadline;
            bool testAlreadyHappened = true;

            if (test.Date is null || test.To is null || test.From is null)
            {
                testAlreadyHappened = false;
            }
            else
            {
                DateTime testEndDateTime = new DateTime(test.Date.Value, test.To.Value);
                if (now < testEndDateTime)
                    testAlreadyHappened = false;
            }

            if (!testAlreadyHappened)
                return Results.BadRequest(
                    "Noten dürfen nur für Prüfungen erfasst werden, die schon stattgefunden haben!");

            var schoolyear = await AdministratorManagementResource.GetSchoolyearDetails(factory, context,
                MiscellaneousMethods.GetCurrentSchoolyear(systemClock));

            Semester currentSemester = Semester.Halbjahr1;

            if (schoolyear is Microsoft.AspNetCore.Http.HttpResults.Ok<SchoolyearDto> schoolyearDto)
            {
                DateOnly deadlineSem1 = DateOnly.FromDateTime(schoolyearDto.Value!.GradingDeadlineSemester1);
                DateOnly deadlineSem2 = DateOnly.FromDateTime(schoolyearDto.Value!.GradingDeadlineSemester2);
                deadlineSemester2 = deadlineSem2;

                gradingDeadline = test.Date > deadlineSem1 ? deadlineSem2 : deadlineSem1;
                currentSemester = DateOnly.FromDateTime(systemClock.Now) > deadlineSem1
                    ? Semester.Halbjahr2
                    : currentSemester;
            }
            else
            {
                return schoolyear;
            }

            if (test.Date < startOfSchoolYear || test.Date > deadlineSemester2)
            {
                return Results.BadRequest(
                    "Noten dürfen nur für Prüfungen des aktuellen Jahres und bis zum Notenschlusses erfasst werden!");
            }
            
            if (test.Grades.FirstOrDefault(g => g.StudentId.Equals(dto.StudentId)) != null)
            {
                if(test.Grades.FirstOrDefault(g => g.StudentId.Equals(dto.StudentId))!.Semester != currentSemester)
                    return Results.BadRequest(
                        "Eine Note kann nur für das Halbjahr erfasst werden, für das sie auch gültig ist!");
            }

            var student = await db.Student
                .AsNoTracking()
                .Where(s => s.StudentId == dto.StudentId).FirstOrDefaultAsync();

            if (student == null) return Results.BadRequest("Ungültige StudentId!");

            if (student.ClassId != test.ClassId)
                return Results.BadRequest(
                    "Ungültiger Schüler/Prüfung. Schüler können nur Noten in Prüfungen haben, die auch in der gleichen Klasse geschrieben werden!");

            if (dto.Grade < 1 || dto.Grade > 6) return Results.BadRequest("Noten dürfen nur zwischen 1 und 6 sein!");

            var grade = await db.Grade
                .Where(g => g.StudentId == dto.StudentId
                            && g.TestId == dto.ExamId).FirstOrDefaultAsync();

            bool isNewGrade = false;

            if (grade is null)
            {
                grade = new Grade
                {
                    TestId = dto.ExamId,
                    StudentId = dto.StudentId,
                    Semester = currentSemester
                };
                isNewGrade = true;
            }

            grade.Result = dto.Grade;

            if (isNewGrade) db.Grade.Add(grade);
            await db.SaveChangesAsync();

            return Results.NoContent();
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }

// Vorher erstellte Prüfung bearbeiten -> Datum, Von, Bis und Raumnummer anpassen
    public static async Task<IResult> ChangeTeacherExamEntry(
        [FromServices] IDbContextFactory<SchulmanagerDbContext> factory, [FromServices] ISystemClock systemClock,
        HttpContext context, ChangeTeacherExamDto dto)
    {
        try
        {
            if (!(context.Items["User"] is UserInfoDto userObject && userObject.Role == UserRole.Teacher))
            {
                return Results.Unauthorized();
            }

            await using var db = await factory.CreateDbContextAsync();

            var exam = await db.Test.Where(p => p.TestId == dto.ExamId)
                .Include(pruefung => pruefung.Classroom)
                .FirstOrDefaultAsync();

            if (exam == null)
            {
                return Results.NotFound("Ungültige PrüfungsId übergeben!");
            }

            TimeOnly from;
            TimeOnly to;
            if (dto.Date != null)
            {
                DateOnly date;
                try
                {
                    date = DateOnly.Parse(dto.Date);
                }
                catch (Exception)
                {
                    return Results.BadRequest("Falsches Datum übergeben!");
                }

                if (date.DayOfWeek is DayOfWeek.Sunday or DayOfWeek.Saturday)
                    return Results.BadRequest("Das angegebene Datum ist kein Unterrichtstag!");

                if (string.IsNullOrEmpty(dto.From) || !TimeOnly.TryParse(dto.From, out from))
                {
                    return Results.BadRequest("Ungültiger oder fehlender Start-Zeitpunkt!");
                }

                if (string.IsNullOrEmpty(dto.To) || !TimeOnly.TryParse(dto.To, out to))
                {
                    return Results.BadRequest("Ungültiger oder fehlender End-Zeitpunkt!");
                }

                DateTime testDtoDateTime = new DateTime(date, from);

                DateTime today = systemClock.Now;
                TimeOnly testTime = exam.From ?? new TimeOnly();
                DateOnly testDate = exam.Date ?? DateOnly.FromDateTime(today);
                DateTime testDateTime = new DateTime(testDate, testTime);

                if (exam.Date is not null && testDateTime < today)
                    return Results.BadRequest(
                        "Die Prüfung kann nicht, nachdem sie begonnen hat, bearbeitet werden!");

                if (testDtoDateTime < today)
                    return Results.BadRequest("Die Prüfung kann nicht in der Vergangenheit stattfinden!");

                // Checken ob an dem Tag schon andere Prüfungen stattfinden (Max. erlaubt: 1 Schulaufgabe || 2 Kurzarbeiten)
                var examsOnChangedDate = await db.Test
                    .AsNoTracking()
                    .Where(t => t.TestId != exam.TestId && t.Date == date && t.ClassId == exam.ClassId)
                    .Select(t => t.Type)
                    .ToListAsync();

                var countMajors = examsOnChangedDate.Count(t => t == TestType.SA);
                var countMinors = examsOnChangedDate.Count(t => t == TestType.KA);

                if (exam.Type == TestType.SA)
                {
                    countMajors++;
                }
                else
                {
                    countMinors++;
                }

                if (countMajors > 0 && countMinors > 0)
                {
                    return Results.BadRequest(
                        $"An diesem Tag findet schon eine {(exam.Type == TestType.SA ? "Kurzarbeit" : "Schulaufgabe")} in dieser Klasse statt!");
                }

                if (countMajors > 1)
                {
                    return Results.BadRequest(
                        "An diesem Tag findet schon eine Schulaufgabe in dieser Klasse statt!");
                }

                if (countMinors > 2)
                {
                    return Results.BadRequest(
                        "An diesem Tag finden schon 2 Kurzarbeiten in dieser Klasse statt!");
                }

                var schoolyear = await AdministratorManagementResource.GetSchoolyearDetails(factory, context,
                    MiscellaneousMethods.GetCurrentSchoolyear(systemClock));

                if (schoolyear is Microsoft.AspNetCore.Http.HttpResults.Ok<SchoolyearDto> schoolyearDto)
                {
                    DateOnly deadlineSem1 = DateOnly.FromDateTime(schoolyearDto.Value!.GradingDeadlineSemester1);
                    DateOnly deadlineSem2 = DateOnly.FromDateTime(schoolyearDto.Value!.GradingDeadlineSemester2);

                    switch (exam.Semester)
                    {
                        case Semester.Halbjahr1:
                            if (date <= new DateOnly(today.Month >= 8 ? today.Year : today.Year - 1, 8, 1)
                                || date > deadlineSem1)
                                return Results.BadRequest(
                                    "Prüfung des 1. Halbjahrs kann nicht vor/am ersten Schultag und nur bis Notenschluss des 1. Halbjahrs stattfinden!");
                            break;
                        case Semester.Halbjahr2:
                            if (date < deadlineSem1 || date > deadlineSem2)
                                return Results.BadRequest(
                                    "Prüfung des 2. Halbjahrs kann nicht vor Notenschluss des 1. Halbjahrs oder nach Notenschluss des 2. Halbjahrs stattfinden!");
                            break;
                    }
                }
                else
                {
                    return schoolyear;
                }

                if (date != exam.Date) exam.Date = date;
            }
            else
            {
                return Results.BadRequest("Das Datum muss angegeben werden!");
            }

            exam.From = from;
            exam.To = to;

            var hours = await db.Hour.AsNoTracking().OrderBy(i => i.Start).ToListAsync();

            var first = hours.FirstOrDefault();
            var last = hours.LastOrDefault();

            if (first == null || last == null)
                return Results.InternalServerError("Die Stunden wurden nicht gefunden!");

            if (exam.From < first.Start || exam.To > last.Start.AddMinutes(last.Length))
                return Results.BadRequest("Die Prüfung findet nicht im Unterrichtszeitraum statt!");

            if (exam is { From: not null, To: not null } && exam.From > exam.To)
                return Results.BadRequest("Start-Zeitpunkt darf nicht größer als End-Zeitpunkt sein!");

            if (dto.RoomNumber != null && (exam.Classroom == null || dto.RoomNumber != exam.Classroom.Number))
            {
                var room = await db.Classroom.AsNoTracking().Where(r => r.Number == dto.RoomNumber)
                    .FirstOrDefaultAsync();

                if (room is null) return Results.NotFound("Ungültige Raumnummer übergeben!");

                exam.Classroom = room;
            }

            await db.SaveChangesAsync();
            return Results.NoContent();
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }

    public static async Task<IResult> GetRoomnumbers([FromServices] IDbContextFactory<SchulmanagerDbContext> factory,
        HttpContext context)
    {
        if (!(context.Items["User"] is UserInfoDto userObject))
        {
            return Results.Unauthorized();
        }

        try
        {
            await using var db = await factory.CreateDbContextAsync();

            var roomNumbers = await db.Classroom.Select(c => c.Number).ToListAsync();

            return Results.Ok(roomNumbers);
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }
}