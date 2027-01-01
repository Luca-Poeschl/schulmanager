using Schulmanager.Core.Entities;

namespace Schulmanager.Core.Models;

public record UserInfoDto(int UserId, string Name, string? Abbreviation, string? Classname, UserRole Role);