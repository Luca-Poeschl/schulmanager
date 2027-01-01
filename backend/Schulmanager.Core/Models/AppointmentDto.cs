namespace Schulmanager.Core.Models;

public record AppointmentDto(
    string Name,
    string? Description,
    DateTime Date,
    string From,
    string To,
    bool Everyone
);