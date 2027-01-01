using System.ComponentModel.DataAnnotations.Schema;

namespace Schulmanager.Core.Entities;

public class Token
{
    [Column("token_id")]
    public int TokenId { get; set; }
    
    [Column("user_id")]
    public int UserId { get; set; }

    public User User { get; set; } = null!;
    
    public required string Value { get; set; }
    
    [Column("expiration_date")]
    public DateTime ExpirationDate { get; set; }
}