using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Schulmanager.Core.db;
using Schulmanager.Core.Models;
using Schulmanager.WS.Methods;
using Schulmanager.WS.Services;

namespace Schulmanager.WS.Resource;

public static class DashboardResource
{
    // Prüfungen für eine Klasse ab bestimmtem Datum abfragen
    public static async Task<IResult> GetExams([FromServices] IDbContextFactory<SchulmanagerDbContext> factory, [FromServices] ISystemClock systemClock,
        HttpContext context, string className,
        DateOnly date, int? limit)
    {
        try
        {
            if (!(context.Items["User"] is UserInfoDto userObject))
            {
                return Results.Unauthorized();
            }
            
            await using var db = await factory.CreateDbContextAsync();

            var nextSchoolyearBegin = MiscellaneousMethods.GetNextSchoolyearBegin(systemClock);

            var examsQuery = db.Test
                .AsNoTracking()
                .Where(p => p.Date != null && p.From != null && p.To != null && p.Classroom != null)
                .Where(p => p.Class.Name == className && p.Date >= date && p.Date < nextSchoolyearBegin)
                .OrderBy(p => p.Date)
                .Select(p => new TestDto(
                    p.Subject.Abbreviation,
                    p.Type.ToString().ToUpper(),
                    p.Classroom!.Number,
                    p.Teacher.Abbreviation,
                    p.Date!.Value.ToDateTime(new TimeOnly()),
                    p.From!.Value.ToString("HH:mm"),
                    p.To!.Value.ToString("HH:mm")));

            if (limit.HasValue)
            {
                examsQuery = examsQuery.Take(limit.Value);
            }

            var exams = await examsQuery.ToListAsync();

            return Results.Ok(exams);
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }

    // Termine für eine Klasse ab bestimmtem Datum abfragen
    public static async Task<IResult> GetAppointments([FromServices] IDbContextFactory<SchulmanagerDbContext> factory, [FromServices] ISystemClock systemClock,
        HttpContext context,
        string className, DateOnly date,
        int? limit)
    {
        try
        {
            if (!(context.Items["User"] is UserInfoDto userObject))
            {
                return Results.Unauthorized();
            }
            
            await using var db = await factory.CreateDbContextAsync();
            
            var nextSchoolyearBegin = MiscellaneousMethods.GetNextSchoolyearBegin(systemClock);
            
            var everyoneResult = await db.Appointment
                .AsNoTracking()
                .Where(t => t.Everyone && t.Date >= date && t.Date < nextSchoolyearBegin)
                .Select(t => new AppointmentDto(t.Name, t.Description,
                    t.Date.ToDateTime(new TimeOnly()), t.From.ToString("HH:mm"),
                    t.To.ToString("HH:mm"), t.Everyone)).ToListAsync();

            var classesResult = await db.AppointmentClass
                .AsNoTracking()
                .Where(t => !t.Appointment.Everyone && t.Class.Name == className && t.Appointment.Date >= date && t.Appointment.Date < nextSchoolyearBegin)
                .Select(t => new AppointmentDto(t.Appointment.Name, t.Appointment.Description,
                    t.Appointment.Date.ToDateTime(new TimeOnly()), t.Appointment.From.ToString("HH:mm"),
                    t.Appointment.To.ToString("HH:mm"), t.Appointment.Everyone)).ToListAsync();
            
            var finalResult = everyoneResult.Concat(classesResult).OrderBy(i => i.Date).ToList();

            if (limit.HasValue)
            {
                finalResult = finalResult.Take(limit.Value).ToList();
            }

            return Results.Ok(finalResult);
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }
}