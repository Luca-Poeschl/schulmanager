using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Schulmanager.Core.db;
using Schulmanager.Core.Entities;
using Schulmanager.Core.Models;
using Schulmanager.WS.Methods;
using Schulmanager.WS.Services;

namespace Schulmanager.WS.Resource;

public static class TeacherDashboardResource
{
    // Prüfungen, die ein Lehrer schreibt ab bestimmtem Datum. Optional pro Klasse filtern
    public static async Task<IResult> GetTeacherExams([FromServices] IDbContextFactory<SchulmanagerDbContext> factory, [FromServices] ISystemClock systemClock,
        HttpContext context,
        string teacherAbbreviation,
        string? className, DateOnly date,
        int? limit)
    {
        if (!(context.Items["User"] is UserInfoDto userObject && userObject.Role == UserRole.Teacher))
        {
            return Results.Unauthorized();
        }
        
        try
        {
            await using var db = await factory.CreateDbContextAsync();

            var nextSchoolyearBegin = MiscellaneousMethods.GetNextSchoolyearBegin(systemClock);
            
            var examsQuery = db.Test
                .AsNoTracking()
                .Where(p => p.Date != null && p.From != null && p.To != null && p.Classroom != null)
                .Where(p => p.Teacher.Abbreviation == teacherAbbreviation && p.Date >= date && p.Date < nextSchoolyearBegin);

            if (className != null)
            {
                examsQuery = examsQuery.Where(p => p.Class.Name == className);
            }

            var finalQuery = examsQuery.OrderBy(p => p.Date)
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
                finalQuery = finalQuery.Take(limit.Value);
            }

            var exams = await finalQuery.ToListAsync();

            return Results.Ok(exams);
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }

    // Termine für einen Lehrer ab bestimmtem Datum abfragen. Optional pro Klasse filtern
    public static async Task<IResult> GetTeacherAppointments([FromServices] IDbContextFactory<SchulmanagerDbContext> factory, [FromServices] ISystemClock systemClock,
        HttpContext context,
        string teacherAbbreviation,
        DateOnly date, string? className,
        int? limit)
    {
        if (!(context.Items["User"] is UserInfoDto userObject && userObject.Role == UserRole.Teacher))
        {
            return Results.Unauthorized();
        }
        
        try
        {
            await using var db = await factory.CreateDbContextAsync();
            
            var nextSchoolyearBegin = MiscellaneousMethods.GetNextSchoolyearBegin(systemClock);

            var appointmentsQuery = db.AppointmentTeacher
                .AsNoTracking()
                .Where(t => !t.Appointment.Everyone && t.Teacher.Abbreviation == teacherAbbreviation && t.Appointment.Date >= date && t.Appointment.Date < nextSchoolyearBegin);

            if (!String.IsNullOrEmpty(className))
            {
                appointmentsQuery =
                    appointmentsQuery.Where(t => t.Appointment.AppointmentClasses.Any(tk => tk.Class.Name == className));
            }
            
            var everyoneQuery = await db.Appointment
                .AsNoTracking()
                .Where(t => t.Everyone && t.Date >= date && t.Date < nextSchoolyearBegin)
                .Select(t => new AppointmentDto(t.Name, t.Description,
                    t.Date.ToDateTime(new TimeOnly()), t.From.ToString("HH:mm"),
                    t.To.ToString("HH:mm"), t.Everyone)).ToListAsync();

            var teacherQuery = await appointmentsQuery
                .OrderBy(t => t.Appointment.Date)
                .Select(t => new AppointmentDto(t.Appointment.Name, t.Appointment.Description,
                    t.Appointment.Date.ToDateTime(new TimeOnly()), t.Appointment.From.ToString("HH:mm"),
                    t.Appointment.To.ToString("HH:mm"), t.Appointment.Everyone)).ToListAsync();
            
            var finalQuery = everyoneQuery.Concat(teacherQuery).OrderBy(i => i.Date).ToList();

            if (limit.HasValue)
            {
                finalQuery = finalQuery.Take(limit.Value).ToList();
            }

            return Results.Ok(finalQuery);
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }
}