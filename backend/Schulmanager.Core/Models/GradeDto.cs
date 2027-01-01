namespace Schulmanager.Core.Models;

public record GradeDto(
    string Abbreviation,
    string Type,
    string Semester,
    int Grade
);