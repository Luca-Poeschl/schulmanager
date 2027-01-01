using Schulmanager.Core.Entities;

namespace Schulmanager.Core.Models;

public record StudentGrade(int StudentId, int Grade, Semester semester);