using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Schulmanager.Core.db;
using Schulmanager.Core.Entities;
using Schulmanager.Core.Models;
using Schulmanager.WS.Methods;
using Schulmanager.WS.Services;

namespace Schulmanager.WS.Resource;

public static class GrademanagerResource
{
    // alle Fächer für eine Klasse in einem bestimmten Schuljahr anhand der Klassen-Abkürzung abfragen
    public static async Task<IResult> GetSubjectsPerClassAbbreviation([FromServices] IDbContextFactory<SchulmanagerDbContext> factory, HttpContext context, string className,
        string classAbbreviation)
    {
        if (!(context.Items["User"] is UserInfoDto userObject && userObject.Role == UserRole.Student))
        {
            return Results.Unauthorized();
        }

        int schoolyear;
        try
        {
            schoolyear = MiscellaneousMethods.GetSchoolyearOfClassAbbreviation(className, classAbbreviation);
        }
        catch (Exception e)
        {
            return Results.BadRequest(e.Message);
        }
        
        string schoolyearStr = schoolyear.ToString();

        try
        {
            await using var db = await factory.CreateDbContextAsync();

            var subjects = await db.SubjectClass
                .Where(f => f.Class.Name == className && f.Schoolyear.Description.StartsWith(schoolyearStr))
                .OrderBy(f => f.Subject.Name)
                .Select(f => new SubjectForClassDto(f.Subject.Name, 
                    f.Subject.Abbreviation, 
                    f.Subject.Tests.Count(i => i.Schoolyear.Description.StartsWith(schoolyearStr) && i.Class.Name == className && i.Semester == Semester.Halbjahr1 && i.Type == TestType.SA), 
                    f.Subject.Tests.Count(i => i.Schoolyear.Description.StartsWith(schoolyearStr) && i.Class.Name == className && i.Semester == Semester.Halbjahr2 && i.Type == TestType.SA), 
                    f.Subject.Tests.Count(i => i.Schoolyear.Description.StartsWith(schoolyearStr) && i.Class.Name == className && i.Semester == Semester.Halbjahr1 && i.Type == TestType.KA), 
                    f.Subject.Tests.Count(i => i.Schoolyear.Description.StartsWith(schoolyearStr) && i.Class.Name == className && i.Semester == Semester.Halbjahr2 && i.Type == TestType.KA)))
                .ToListAsync();

            if (subjects.Count == 0)
            {
                return Results.NotFound();
            }

            return Results.Ok(subjects);
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }
    
    // alle Fächer holen
    public static async Task<IResult> GetSubjects([FromServices] IDbContextFactory<SchulmanagerDbContext> factory, HttpContext context)
    {
        if (!(context.Items["User"] is UserInfoDto userObject && userObject.Role >= UserRole.Student))
        {
            return Results.Unauthorized();
        }

        try
        {
            await using var db = await factory.CreateDbContextAsync();
            
            var subjects = await db.Subject
                .AsNoTracking()
                .Select(s => new SubjectDto(s.Name, s.Abbreviation))
                .ToListAsync();
            
            return Results.Ok(subjects);
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }

    // alle Noten von einem Schüler in einem bestimmten Jahr abfragen
    public static async Task<IResult> GetGrades([FromServices] IDbContextFactory<SchulmanagerDbContext> factory, [FromServices] ISystemClock systemClock,
        HttpContext context, string studentLogin,
        string className,
        string classAbbreviation)
    {
        if (!(context.Items["User"] is UserInfoDto userObject && userObject.Role == UserRole.Student))
        {
            return Results.Unauthorized();
        }
        
        int schoolyear;
        try
        {
            schoolyear = MiscellaneousMethods.GetSchoolyearOfClassAbbreviation(className, classAbbreviation);
        }
        catch (Exception e)
        {
            return Results.BadRequest(e.Message);
        }

        try
        {
            await using var db = await factory.CreateDbContextAsync();
            
            var schoolyearBegin = new DateOnly(schoolyear, 8, 1);
            var schoolyearEnd = new DateOnly(schoolyear + 1, 8, 1);
            
            var schoolyearDescription = $"{schoolyear}/" + ("" + (schoolyear + 1)).Substring(2);

            var schoolyearId = await db.Schoolyear
                .AsNoTracking()
                .Where(s => s.Description == schoolyearDescription)
                .Select(s => s.SchoolyearId)
                .FirstOrDefaultAsync();

            var grades = await db.Grade
                .AsNoTracking()
                .Where(n => n.Student.User.Username == studentLogin
                            && n.Test.Date >= schoolyearBegin
                            && n.Test.Date < schoolyearEnd && n.Test.SchoolyearId == schoolyearId)
                .Select(n => new GradeDto(n.Test.Subject.Abbreviation, n.Test.Type.ToString(),
                    n.Semester.ToString(),
                    n.Result))
                .ToListAsync();

            return Results.Ok(grades);
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }

    // alle Klassen in den der Schüler jemals war abfragen
    public static async Task<IResult> GetStudentClasses([FromServices] IDbContextFactory<SchulmanagerDbContext> factory, HttpContext context,
        string studentLogin)
    {
        if (!(context.Items["User"] is UserInfoDto userObject && userObject.Role == UserRole.Student))
        {
            return Results.Unauthorized();
        }
        
        try
        {
            await using var db = await factory.CreateDbContextAsync();

            List<ClassNameDto> classes = new List<ClassNameDto>();

            var currentClass = await db.Student
                .AsNoTracking()
                .Where(s => s.User.Username == studentLogin)
                .Select(s => s.Class.Name)
                .FirstOrDefaultAsync();

            if (currentClass == null)
            {
                return Results.BadRequest();
            }

            int schoolyear = DateTime.Today.Month < 8 ? DateTime.Today.Year - 1 : DateTime.Today.Year;

            string abbreviation = MiscellaneousMethods.GetClassAbbreviation(currentClass, schoolyear);

            classes.Add(new ClassNameDto(abbreviation, currentClass));

            while (true)
            {
                schoolyear--;
                int currentSchoolyearScope = schoolyear;
                var examClass = await db.Grade
                    .AsNoTracking()
                    .Where(n => n.Student.User.Username == studentLogin &&
                                n.Test.Date >= new DateOnly(currentSchoolyearScope, 8, 1) &&
                                n.Test.Date < new DateOnly(currentSchoolyearScope + 1, 8, 1))
                    .Select(n => n.Test.Class.Name)
                    .FirstOrDefaultAsync();

                if (examClass == null)
                {
                    break;
                }

                currentClass = examClass;
                abbreviation = MiscellaneousMethods.GetClassAbbreviation(currentClass, currentSchoolyearScope);
                classes.Add(new ClassNameDto(abbreviation, currentClass));
            }

            return Results.Ok(classes);
        }
        catch (Exception e)
        {
            return Results.InternalServerError(e.Message);
        }
    }
}