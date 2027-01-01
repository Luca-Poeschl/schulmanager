namespace Schulmanager.Core.Models;

public record SubstitutionDto(
    string Group,
    int Day,
    int Hour,
    string Subject,
    int Room,
    string Teacher,
    string ClassName
);
