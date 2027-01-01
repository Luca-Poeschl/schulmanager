using System.ComponentModel.DataAnnotations.Schema;

namespace Schulmanager.Core.Entities;

public class User
{
    [Column("user_id")]
    public int UserId { get; set; }
    
    public required string Username { get; set; }
    
    [Column("first_name")]
    public required string FirstName { get; set; }

    [Column("last_name")]
    public required string LastName { get; set; }
    
    public UserRole Role { get; set; }
    
    [Column("last_seen")]
    public DateTime LastSeen { get; set; }

    public List<Student> Students { get; set; } = [];
    public List<Teacher> Teachers { get; set; } = [];
    public List<Administrator> Administrators { get; set; } = [];
}