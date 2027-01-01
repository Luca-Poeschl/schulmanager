namespace Schulmanager.Core.Models;

public record SubjectDto(
    string Subject,
    string Abbreviation
    // Fachgruppe hier noch zurückgeben, aber dafür muss die Fachgruppe von vorherigen Jahren in der DB gespeichert werden
);