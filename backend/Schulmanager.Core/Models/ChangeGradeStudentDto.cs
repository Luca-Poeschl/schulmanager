using Schulmanager.Core.Entities;

namespace Schulmanager.Core.Models;

public record ChangeGradeStudentDto(int ExamId, int StudentId, int Grade, Semester? Semester);