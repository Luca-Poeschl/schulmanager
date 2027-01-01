namespace Schulmanager.Core.Models;

public record SubjectForClassDto(
    string Subject,
    string Abbreviation,
    int CountMajorSem1,
    int CountMajorSem2,
    int CountMinorSem1,
    int CountMinorSem2
);