using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Schulmanager.Core.db;
using Schulmanager.Core.Entities;
using Schulmanager.Core.Models;
using Schulmanager.WS.Methods;
using Schulmanager.WS.Services;

namespace Schulmanager.WS.Resource;

public static class TeacherTimetableResource
{
    // Lehrer-Unterrichte pro Tag, die er in einer bestimmten Klasse hat
    public static async Task<IResult> GetTeacherLessonsPerClassPerDay(
        [FromServices] IDbContextFactory<SchulmanagerDbContext> factory, [FromServices] ISystemClock systemClock,
        HttpContext context,
        string teacherAbbreviation,
        string className, int? calendarWeek, int? year, int? day)
    {
        if (!(context.Items["User"] is UserInfoDto userObject && userObject.Role == UserRole.Teacher))
        {
            return Results.Unauthorized();
        }
        
        return await TimetableResource.GetLessonsPerDay(factory, systemClock, context, className, calendarWeek, year, day,
            teacherAbbreviation);
    }

    // Lehrer-Unterrichte pro Woche, die er in einer bestimmten Klasse hat
    public static async Task<IResult> GetTeacherLessonsPerClassPerWeek(
        [FromServices] IDbContextFactory<SchulmanagerDbContext> factory, [FromServices] ISystemClock systemClock,
        HttpContext context,
        string teacherAbbreviation,
        string className, int? calendarWeek, int? year)
    {
        // Falls DB nicht erreichbar ist
        try
        {
            if (!(context.Items["User"] is UserInfoDto userObject && userObject.Role == UserRole.Teacher))
            {
                return Results.Unauthorized();
            }
            
            List<LessonDto> lessons = new List<LessonDto>();
            for (int i = 1; i <= 5; i++)
            {
                var result = await TimetableResource.GetLessonsPerDay(factory, systemClock, context, className, calendarWeek, year, i,
                    teacherAbbreviation);

                if (result is Microsoft.AspNetCore.Http.HttpResults.Ok<List<LessonDto>> resultDtos)
                {
                    if (resultDtos.Value != null) lessons.AddRange(resultDtos.Value);
                }
                else
                {
                    return result;
                }
            }

            return Results.Ok(lessons);
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }

    // Lehrer-Unterrichte pro Tag
    public static async Task<IResult> GetTeacherLessonsPerDay(
        [FromServices] IDbContextFactory<SchulmanagerDbContext> factory, [FromServices] ISystemClock systemClock,
        HttpContext context,
        string teacherAbbreviation, int? calendarWeek, int? year, int? day)
    {
        if (!(context.Items["User"] is UserInfoDto userObject && userObject.Role == UserRole.Teacher))
        {
            return Results.Unauthorized();
        }

        var today = systemClock.Now;
        calendarWeek ??= ISOWeek.GetWeekOfYear(today);

        year ??= today.Year;

        day ??= (int?)today.DayOfWeek;

        DateTime monday;
        // Falls die übergebenen Parameter int sind aber die Werte keinen Sinn machen
        try
        {
            monday = ISOWeek.ToDateTime((int)year, (int)calendarWeek, DayOfWeek.Monday);
        }
        catch (Exception)
        {
            return Results.BadRequest();
        }

        DateOnly searchedDay =
            DateOnly.FromDateTime(
                monday.AddDays((int)day - 1)); // -1, weil am Montag (day = 1) Dienstag rauskommen würde

        if (day > 5 || day < 1)
        {
            searchedDay =
                DateOnly.FromDateTime(monday
                    .AddDays(7)); // nächster Montag wird angezeigt an Samstagen + Sonntagen
            day = 1;
        }

        int schoolYear = monday.Month < 8 ? (int)year - 1 : (int)year;
        DateOnly nextSchoolYearStart = new DateOnly(schoolYear + 1, 8, 1);

        // Falls DB nicht erreichbar ist
        try
        {
            await using var db = await factory.CreateDbContextAsync();

            var currentStundenplanIds = await db.Timetable
                .AsNoTracking()
                .Where(s => s.ValidFrom <= searchedDay &&
                            s.ValidFrom < nextSchoolYearStart)
                .GroupBy(s => s.Class.Name)
                // Für jede Klasse den neusten Stundenplan
                .Select(s =>
                    s.OrderByDescending(st => st.ValidFrom).Select(su => su.TimetableId).FirstOrDefault())
                .ToListAsync();

            var lessons = await db.Lesson
                .AsNoTracking()
                .Where(u => currentStundenplanIds.Contains(u.TimetableId) && u.Day == day &&
                            u.Teacher.Abbreviation == teacherAbbreviation)
                .Select(u => new LessonDto(u.Group.ToString(), u.Day,
                    u.HourId,
                    u.Subject.Abbreviation, u.Classroom.Number, u.Teacher.Abbreviation, u.Subject.Color,
                    u.Timetable.Class.Name)).ToListAsync();

            return Results.Ok(lessons);
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }

    // Lehrer-Unterrichte pro Woche
    public static async Task<IResult> GetTeacherLessonsPerWeek(
        [FromServices] IDbContextFactory<SchulmanagerDbContext> factory, [FromServices] ISystemClock systemClock,
        HttpContext context,
        string teacherAbbreviation,
        int? calendarWeek, int? year)
    {
        // Falls DB nicht erreichbar ist
        try
        {
            if (!(context.Items["User"] is UserInfoDto userObject && userObject.Role == UserRole.Teacher))
            {
                return Results.Unauthorized();
            }
            
            List<LessonDto> lessons = new List<LessonDto>();
            for (int i = 1; i <= 5; i++)
            {
                var result = await GetTeacherLessonsPerDay(factory, systemClock, context, teacherAbbreviation, calendarWeek, year, i);

                if (result is Microsoft.AspNetCore.Http.HttpResults.Ok<List<LessonDto>> resultDtos)
                {
                    if (resultDtos.Value != null) lessons.AddRange(resultDtos.Value);
                }
                else
                {
                    return result;
                }
            }

            return Results.Ok(lessons);
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }

    // Klassen, die ein Lehrer dieses Jahr unterrichtet
    public static async Task<IResult> GetTeacherClasses(
        [FromServices] IDbContextFactory<SchulmanagerDbContext> factory, [FromServices] ISystemClock systemClock,
        HttpContext context,
        string teacherAbbreviation)
    {
        // Falls DB nicht erreichbar ist
        try
        {
            if (!(context.Items["User"] is UserInfoDto userObject && userObject.Role == UserRole.Teacher))
            {
                return Results.Unauthorized();
            }
            
            await using var db = await factory.CreateDbContextAsync();

            var now = systemClock.Now;
            int schoolYear = now.Month < 8 ? now.Year - 1 : now.Year;
            DateOnly thisSchoolYearStart = new DateOnly(schoolYear, 8, 1);
            DateOnly nextSchoolYearStart = MiscellaneousMethods.GetNextSchoolyearBegin(systemClock);

            // Klassen, die der Lehrer im aktuellen Schuljahr noch unterrichtet ODER noch in Vertretung hat
            var classes = await db.Class
                .AsNoTracking()
                .Where(c => c.Timetables.Any(t => t.ValidFrom >= thisSchoolYearStart
                                && t.ValidFrom < nextSchoolYearStart 
                                && t.Lessons.Any(l => l.Teacher.Abbreviation == teacherAbbreviation))
                            || c.Substitutions.Any(s => s.Teacher.Abbreviation == teacherAbbreviation
                                                        && s.Date >= thisSchoolYearStart && s.Date < nextSchoolYearStart))
                .Select(c => new ClassDto(c.Name))
                .ToListAsync();

            var sortedClasses = MiscellaneousMethods.OrderClasses(classes);

            return Results.Ok(sortedClasses);
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }

    // Lehrer-Vertretungen pro Tag, die er in einer bestimmten Klasse hat
    public static async Task<IResult> GetTeacherReplacementsPerClassPerDay(
        [FromServices] IDbContextFactory<SchulmanagerDbContext> factory, [FromServices] ISystemClock systemClock,
        HttpContext context,
        string teacherAbbreviation,
        string className, int? calendarWeek, int? year, int? day)
    {
        if (!(context.Items["User"] is UserInfoDto userObject && userObject.Role == UserRole.Teacher))
        {
            return Results.Unauthorized();
        }
        
        return await TimetableResource.GetReplacementsPerDay(factory, systemClock, context, className, calendarWeek, year, day,
            teacherAbbreviation);
    }

    // Lehrer-Vertretungen pro Woche, die er in einer bestimmten Klasse hat
    public static async Task<IResult> GetTeacherReplacementsPerClassPerWeek(
        [FromServices] IDbContextFactory<SchulmanagerDbContext> factory, [FromServices] ISystemClock systemClock,
        HttpContext context,
        string teacherAbbreviation,
        string className, int? calendarWeek, int? year)
    {
        // Falls DB nicht erreichbar ist
        try
        {
            if (!(context.Items["User"] is UserInfoDto userObject && userObject.Role == UserRole.Teacher))
            {
                return Results.Unauthorized();
            }
            
            List<SubstitutionDto> substitutions = new List<SubstitutionDto>();
            for (int i = 1; i <= 5; i++)
            {
                var result = await TimetableResource.GetReplacementsPerDay(factory, systemClock, context, className, calendarWeek, year, i,
                    teacherAbbreviation);

                if (result is Microsoft.AspNetCore.Http.HttpResults.Ok<List<SubstitutionDto>> resultDtos)
                {
                    if (resultDtos.Value != null) substitutions.AddRange(resultDtos.Value);
                }
                else
                {
                    return result;
                }
            }

            return Results.Ok(substitutions);
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }

    // Lehrer-Vertretungen pro Tag
    public static async Task<IResult> GetTeacherReplacementsPerDay(
        [FromServices] IDbContextFactory<SchulmanagerDbContext> factory, [FromServices] ISystemClock systemClock,
        HttpContext context,
        string teacherAbbreviation,
        int? calendarWeek, int? year, int? day)
    {
        if (!(context.Items["User"] is UserInfoDto userObject && userObject.Role == UserRole.Teacher))
        {
            return Results.Unauthorized();
        }
        
        var today = systemClock.Now;
        calendarWeek ??= ISOWeek.GetWeekOfYear(today);

        year ??= today.Year;

        day ??= (int?)today.DayOfWeek;

        DateTime monday;
        // Falls die übergebenen Parameter int sind aber die Werte keinen Sinn machen
        try
        {
            monday = ISOWeek.ToDateTime((int)year, (int)calendarWeek, DayOfWeek.Monday);
        }
        catch (Exception)
        {
            return Results.BadRequest();
        }

        DateOnly searchedDay =
            DateOnly.FromDateTime(
                monday.AddDays((int)day - 1)); // -1, weil am Montag (day = 1) Dienstag rauskommen würde

        if (day > 5 || day < 1)
        {
            searchedDay =
                DateOnly.FromDateTime(monday
                    .AddDays(7)); // nächster Montag wird angezeigt an Samstagen + Sonntagen
        }

        // Falls DB nicht erreichbar ist
        try
        {
            await using var db = await factory.CreateDbContextAsync();

            var replacements = await db.Substitution
                .AsNoTracking()
                .Where(s => s.Date == searchedDay && s.Teacher.Abbreviation == teacherAbbreviation)
                .Select(r => new SubstitutionDto(r.Group.ToString(), (int)r.Date.DayOfWeek, r.HourId,
                    r.Subject.Abbreviation,
                    r.Classroom.Number,
                    r.Teacher.Abbreviation,
                    r.Class.Name))
                .ToListAsync();
            
            return Results.Ok(replacements);
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }

    // Lehrer-Vertretungen pro Woche
    public static async Task<IResult> GetTeacherReplacementsPerWeek(
        [FromServices] IDbContextFactory<SchulmanagerDbContext> factory, [FromServices] ISystemClock systemClock,
        HttpContext context,
        string teacherAbbreviation,
        int? calendarWeek, int? year)
    {
        // Falls DB nicht erreichbar ist
        try
        {
            if (!(context.Items["User"] is UserInfoDto userObject && userObject.Role == UserRole.Teacher))
            {
                return Results.Unauthorized();
            }
            
            List<SubstitutionDto> substitutions = new List<SubstitutionDto>();
            for (int i = 1; i <= 5; i++)
            {
                var result = await GetTeacherReplacementsPerDay(factory, systemClock, context, teacherAbbreviation, calendarWeek, year, i);

                if (result is Microsoft.AspNetCore.Http.HttpResults.Ok<List<SubstitutionDto>> resultDtos)
                {
                    if (resultDtos.Value != null) substitutions.AddRange(resultDtos.Value);
                }
                else
                {
                    return result;
                }
            }

            return Results.Ok(substitutions);
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }
}
