using Schulmanager.Core.Entities;

namespace Schulmanager.Core.Models;

public record TestDto(
    string Subject,
    string Type,
    int Room,
    string Teacher,
    DateTime Date,
    string From,
    string To
);