using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Schulmanager.Core.db;
using Schulmanager.Core.Entities;
using Schulmanager.Core.Models;
using Schulmanager.WS.Services;

namespace Schulmanager.WS.Methods;

public static class MiscellaneousMethods
{
    public static List<ClassDto> OrderClasses(List<ClassDto> listToOrder)
    {
        // nach bfs, fs sortieren und Jahr absteigend und ik vor fi
        return listToOrder
            .OrderBy(k => k.Name.StartsWith("bfs") ? 1 : k.Name.StartsWith("fs") ? 2 : 3)
            .ThenByDescending(k => int.Parse(Regex.Match(k.Name, @"\d+").Value))
            .ThenBy(k => k.Name.EndsWith("ik") ? 1 : k.Name.EndsWith("fi") ? 2 : 3)
            .ToList();
    }

    public static string GetClassAbbreviation(string currentClass, int schoolyear)
    {
        bool classIsFs = currentClass.StartsWith("fs");
        string abbreviation =
            "" + (schoolyear - int.Parse(Regex.Match(currentClass, @"\d+").Value) + (classIsFs ? 11 : 10));

        if (currentClass.StartsWith("bfs"))
        {
            switch (currentClass.Substring(currentClass.Length - 2))
            {
                case "fi":
                    abbreviation += "b";
                    break;
                case "ik":
                    abbreviation += "a";
                    break;
            }
        }

        if (classIsFs) abbreviation = "F" + abbreviation;

        return abbreviation;
    }

    public static int GetSchoolyearOfClassAbbreviation(string className, string abbreviation)
    {
        bool classIsFs = className.StartsWith("fs");
        return int.Parse(Regex.Match(className, @"\d+").Value) + int.Parse(Regex.Match(abbreviation, @"\d+").Value) -
               (classIsFs ? 11 : 10);
    }

    public static string GetCurrentSchoolyear(ISystemClock systemClock)
    {
        var jetzt = systemClock.Now;
        return jetzt.Month >= 8
            ? $"{jetzt.Year}/" + ("" + (jetzt.Year + 1))[2..]
            : $"{jetzt.Year - 1}/" + ("" + jetzt.Year)[2..];
    }
    
    public static string GetNextSchoolyear(ISystemClock systemClock)
    {
        var jetzt = systemClock.Now;
        return jetzt.Month >= 8
            ? $"{jetzt.Year + 1}/" + ("" + (jetzt.Year + 2))[2..]
            : $"{jetzt.Year}/" + ("" + (jetzt.Year + 1))[2..];
    }

    public static DateOnly GetNextSchoolyearBegin(ISystemClock systemClock)
    {
        var currentSchoolyear = GetCurrentSchoolyear(systemClock);
        var nextSchoolyearBegin = new DateOnly(int.Parse(currentSchoolyear.Substring(0, 4)) + 1, 8, 1);

        return nextSchoolyearBegin;
    }

    public static DateOnly GetCurrentSchoolyearBegin(ISystemClock systemClock)
    {
        var currentSchoolyear = GetCurrentSchoolyear(systemClock);
        var schoolyearBegin = new DateOnly(int.Parse(currentSchoolyear.Substring(0, 4)), 8, 1);

        return schoolyearBegin;
    }

    public static async Task<int?> GetNextSchoolyearId(SchulmanagerDbContext db, ISystemClock systemClock)
    {
        var nextSchoolyear = GetNextSchoolyear(systemClock);

        var schoolyearId = await db.Schoolyear.AsNoTracking()
            .Where(s => s.Description == nextSchoolyear)
            .Select(s => s.SchoolyearId)
            .FirstOrDefaultAsync();

        return schoolyearId;
    }

    public static async Task CreateAmountTeacherExams(SchulmanagerDbContext db,
        int amountExams, TestType testType, Semester semester, int subjectId, int classId, int teacherId,
        int schoolyearId)
    {
        var testIdsNextSchoolyear = await db.Test
            .AsNoTracking()
            .Where(t => t.SchoolyearId == schoolyearId &&
                        t.ClassId == classId && t.Semester == semester && t.Type == testType
                        && t.SubjectId == subjectId && t.TeacherId == teacherId)
            .Select(t => t.TestId)
            .ToListAsync();

        var differenceExistingToCreateTests = testIdsNextSchoolyear.Count - amountExams;

        if (differenceExistingToCreateTests > 0)
        {
            for (int i = 0; i < differenceExistingToCreateTests; i++)
            {
                var idsToDelete = testIdsNextSchoolyear.TakeLast(differenceExistingToCreateTests).ToList();

                await db.Test
                    .Where(t => idsToDelete.Contains(t.TestId))
                    .ExecuteDeleteAsync();
            }
        }
        else
        {
            for (int i = 0; i < -differenceExistingToCreateTests; ++i)
            {
                Test test = new Test()
                {
                    Type = testType,
                    Semester = semester,
                    SubjectId = subjectId,
                    ClassId = classId,
                    TeacherId = teacherId,
                    SchoolyearId = schoolyearId
                };

                db.Test.Add(test);
            }
        }
    }

    public static async Task<IResult> GetClassesOfSchoolyear(SchulmanagerDbContext db,
        int schoolyearBeginYear)
    {
        var classes = await db.Class
            .AsNoTracking()
            .Select(k => new ClassDto(k.Name))
            .ToListAsync();

        if (classes.Count == 0)
        {
            return Results.NotFound();
        }

        var classesNextYear = new List<ClassDto>();

        foreach (var classDto in classes)
        {
            var yearDifference = schoolyearBeginYear - int.Parse(Regex.Match(classDto.Name, @"\d+").Value);
            if (yearDifference >= 0
                && (classDto.Name.StartsWith("bfs")
                    && yearDifference < 3
                    || classDto.Name.StartsWith("fs")
                    && yearDifference < 2))
            {
                classesNextYear.Add(classDto);
            }
        }

        var sortedClasses = OrderClasses(classesNextYear);
        return Results.Ok(sortedClasses);
    }

    public static async Task CheckAndCreateSchoolyear(SchulmanagerDbContext db, string thisSchoolyear,
        string nextSchoolyear)
    {
        var firstQuery = await db.Schoolyear.Where(s => s.Description == thisSchoolyear)
            .AsNoTracking()
            .FirstOrDefaultAsync();

        if (firstQuery == null)
        {
            Schoolyear schoolyear = new Schoolyear()
            {
                Description = thisSchoolyear,
                GradingDeadlineSemester1 =
                    new DateOnly(
                        int.Parse(
                            thisSchoolyear.Substring(0, 2) + thisSchoolyear.Substring(thisSchoolyear.Length - 2)), 2,
                        15),
                GradingDeadlineSemester2 =
                    new DateOnly(
                        int.Parse(
                            thisSchoolyear.Substring(0, 2) + thisSchoolyear.Substring(thisSchoolyear.Length - 2)), 7,
                        15)
            };

            await db.AddAsync(schoolyear);
        }

        var secondQuery = await db.Schoolyear.Where(s => s.Description == nextSchoolyear)
            .AsNoTracking()
            .FirstOrDefaultAsync();

        if (secondQuery == null)
        {
            Schoolyear schoolyear = new Schoolyear()
            {
                Description = nextSchoolyear,
                GradingDeadlineSemester1 =
                    new DateOnly(
                        int.Parse(
                            nextSchoolyear.Substring(0,2) + nextSchoolyear.Substring(nextSchoolyear.Length - 2)), 2,
                        15),
                GradingDeadlineSemester2 =
                    new DateOnly(
                        int.Parse(
                            nextSchoolyear.Substring(0,2) + nextSchoolyear.Substring(nextSchoolyear.Length - 2)), 7,
                        15)
            };

            await db.AddAsync(schoolyear);
        }
    }

    public static async Task CheckAndCreateClasses(SchulmanagerDbContext db, string thisSchoolyear,
        string nextSchoolyear)
    {
        int[] yearsToCheck = [int.Parse(thisSchoolyear[..4]), int.Parse(nextSchoolyear[..4])];

        foreach (var year in yearsToCheck)
        {
            var newClasses = new List<string>
            {
                $"bfs{year}ik",
                $"bfs{year}fi",
                $"fs{year}"
            };

            var classesAlreadyExist = await db.Class
                .AsNoTracking()
                .Where(c => newClasses.Contains(c.Name))
                .Select(k => k.Name)
                .ToListAsync();

            var classesToCreate = newClasses.Where(c => !classesAlreadyExist.Contains(c)).ToList();

            foreach (var classCreate in classesToCreate)
            {
                await db.Class.AddAsync(new Class() { Name = classCreate });
            }
        }
    }
}