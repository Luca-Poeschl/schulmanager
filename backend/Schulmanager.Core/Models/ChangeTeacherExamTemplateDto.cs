namespace Schulmanager.Core.Models;

public record ChangeTeacherExamTemplateDto(string TeacherAbbreviation, string ClassName, string SubjectAbbreviation, int AmountMinorSemester1, int AmountMajorSemester1, int AmountMinorSemester2, int AmountMajorSemester2);