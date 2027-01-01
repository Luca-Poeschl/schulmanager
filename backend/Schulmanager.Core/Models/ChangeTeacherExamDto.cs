namespace Schulmanager.Core.Models;

// String statt DateOnly/TimeOnly, weil Swashbuckle (wir haben 6.5) erst ab Version 7 diese Datentypen unterstützt
public record ChangeTeacherExamDto(int ExamId, string? Date, string? From, string? To, int? RoomNumber);