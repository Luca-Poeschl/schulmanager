using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Schulmanager.Core.db;
using Schulmanager.Core.Models;
using Schulmanager.WS.Methods;
using Schulmanager.WS.Services;

namespace Schulmanager.WS.Resource;

public static class TimetableResource
{
    // Unterrichte pro Tag abfragen für bestimmte Klasse mit Kalenderwoche* und Jahr*
    // * - Optional wird automatisch vom Server festgestellt
    public static async Task<IResult> GetLessonsPerDay([FromServices] IDbContextFactory<SchulmanagerDbContext> factory,
        [FromServices] ISystemClock systemClock, HttpContext context,
        string className,
        int? calendarWeek, int? year, int? day, string? teacherAbbreviation)
    {
        if (!(context.Items["User"] is UserInfoDto userObject))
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

        DateOnly
            searchedDay =
                DateOnly.FromDateTime(
                    monday.AddDays((int)day - 1)); // -1, weil am Montag (day = 1) Dienstag rauskommen würde

        if (day > 5 || day < 1)
        {
            searchedDay =
                DateOnly.FromDateTime(monday.AddDays(7)); // nächster Montag wird angezeigt an Samstagen + Sonntagen
            day = 1;
        }

        int schoolYear = monday.Month < 8 ? (int)year - 1 : (int)year;
        DateOnly nextSchoolYearStart = new DateOnly(schoolYear + 1, 8, 1);

        // Falls DB nicht erreichbar ist
        try
        {
            await using var db = await factory.CreateDbContextAsync();

            var currentStundenplanId = await db.Timetable
                .AsNoTracking()
                .Where(s => s.Class.Name == className && s.ValidFrom <= searchedDay &&
                            s.ValidFrom < nextSchoolYearStart)
                .OrderByDescending(s => s.ValidFrom)
                .Select(s => s.TimetableId)
                .FirstOrDefaultAsync();

            var lessonsResult = db.Lesson
                .AsNoTracking()
                .Where(u => u.TimetableId == currentStundenplanId && u.Day == day);

            if (teacherAbbreviation != null)
            {
                lessonsResult = lessonsResult.Where(u => u.Teacher.Abbreviation == teacherAbbreviation);
            }

            var lessons = await lessonsResult.Select(u => new LessonDto(u.Group.ToString(), u.Day, u.HourId,
                u.Subject.Abbreviation, u.Classroom.Number, u.Teacher.Abbreviation, u.Subject.Color,
                u.Timetable.Class.Name)).ToListAsync();

            return Results.Ok(lessons);
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }

    // Unterrichte pro Woche abfragen für bestimmte Klasse mit Kalenderwoche* und Jahr*
    // * - Optional wird automatisch vom Server festgestellt
    public static async Task<IResult> GetLessonsPerWeek([FromServices] IDbContextFactory<SchulmanagerDbContext> factory,
        [FromServices] ISystemClock systemClock, HttpContext context,
        string className, int? calendarWeek, int? year)
    {
        // Falls DB nicht erreichbar ist
        try
        {
            if (!(context.Items["User"] is UserInfoDto userObject))
            {
                return Results.Unauthorized();
            }
            
            List<LessonDto> lessons = new List<LessonDto>();
            for (int i = 1; i <= 5; i++)
            {
                var result = await GetLessonsPerDay(factory, systemClock, context, className, calendarWeek, year, i, null);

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

    // Unterrichtszeiten abfragen
    public static async Task<IResult> GetHours([FromServices] IDbContextFactory<SchulmanagerDbContext> factory, HttpContext context)
    {
        try
        {
            if (!(context.Items["User"] is UserInfoDto userObject))
            {
                return Results.Unauthorized();
            }
            
            await using var db = await factory.CreateDbContextAsync();

            var hours = await db.Hour
                .AsNoTracking()
                .OrderBy(s => s.Start)
                .Select(s => new HourDto(s.HourId, s.Start.ToString("HH:mm"), s.Length))
                .ToListAsync();

            if (hours.Count == 0)
            {
                return Results.NotFound();
            }

            return Results.Ok(hours);
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }

    // alle Klassen des aktuellen Schuljahres abfragen
    public static async Task<IResult> GetClasses([FromServices] IDbContextFactory<SchulmanagerDbContext> factory,
        [FromServices] ISystemClock systemClock, HttpContext context)
    {
        try
        {
            if (!(context.Items["User"] is UserInfoDto userObject))
            {
                return Results.Unauthorized();
            }
            
            await using var db = await factory.CreateDbContextAsync();
            var schoolyearBeginYear = MiscellaneousMethods.GetCurrentSchoolyearBegin(systemClock).Year;

            return await MiscellaneousMethods.GetClassesOfSchoolyear(db, schoolyearBeginYear);
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }

    // alle Vertretungen von einer Klasse an einem bestimmten Tag abfragen
    public static async Task<IResult> GetReplacementsPerDay(
        [FromServices] IDbContextFactory<SchulmanagerDbContext> factory, [FromServices] ISystemClock systemClock,
        HttpContext context,
        string className, int? calendarWeek,
        int? year, int? day, string? teacherAbbreviation)
    {
        if (!(context.Items["User"] is UserInfoDto userObject))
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
                DateOnly.FromDateTime(monday.AddDays(7)); // nächster Montag wird angezeigt an Samstagen + Sonntagen
        }

        try
        {
            await using var db = await factory.CreateDbContextAsync();

            var replacementsResult = db.Substitution
                .AsNoTracking()
                .Where(r => r.Class.Name == className && r.Date == searchedDay);

            if (teacherAbbreviation != null)
                replacementsResult = replacementsResult.Where(r => r.Teacher.Abbreviation == teacherAbbreviation);

            var replacements = await replacementsResult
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

    // alle Vertretungen von einer Klasse in einer bestimmten Woche abfragen
    public static async Task<IResult> GetReplacementsPerWeek(
        [FromServices] IDbContextFactory<SchulmanagerDbContext> factory, [FromServices] ISystemClock systemClock, 
        HttpContext context,
        string className, int? calendarWeek, int? year, string? teacherAbbreviation)
    {
        // Falls DB nicht erreichbar ist
        try
        {
            if (!(context.Items["User"] is UserInfoDto userObject))
            {
                return Results.Unauthorized();
            }
            
            List<SubstitutionDto> replacements = new List<SubstitutionDto>();
            for (int i = 1; i <= 5; i++)
            {
                var result = await GetReplacementsPerDay(factory, systemClock, context, className, calendarWeek, year, i, teacherAbbreviation);

                if (result is Microsoft.AspNetCore.Http.HttpResults.Ok<List<SubstitutionDto>> resultDtos)
                {
                    if (resultDtos.Value != null) replacements.AddRange(resultDtos.Value);
                }
                else
                {
                    return result;
                }
            }

            return Results.Ok(replacements);
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }
}
