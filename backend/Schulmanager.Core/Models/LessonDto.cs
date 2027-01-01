using Schulmanager.Core.Entities;

namespace Schulmanager.Core.Models;

public record LessonDto(
    string Group,
    int Day,
    int Hour,
    string Subject,
    int Room,
    string Teacher,
    string Color,
    string ClassName
);
