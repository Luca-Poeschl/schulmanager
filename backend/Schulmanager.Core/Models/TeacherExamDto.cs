using Schulmanager.Core.Entities;

namespace Schulmanager.Core.Models;

public record TeacherExamDto(int ExamId, DateTime? Date, TestType Type, Semester Semester, string? From, string? To, string SubjectAbbreviation, string SubjectName, string ClassName, int? RoomNumber);