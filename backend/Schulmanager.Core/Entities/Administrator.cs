using System.ComponentModel.DataAnnotations.Schema;

namespace Schulmanager.Core.Entities;

public class Administrator
{
    [Column("administrator_id")]
    public int AdministratorId { get; set; }
    
    [Column("user_id")]
    public int UserId { get; set; }

    public User User { get; set; } = null!;
}