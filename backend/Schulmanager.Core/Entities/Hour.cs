using System.ComponentModel.DataAnnotations.Schema;

namespace Schulmanager.Core.Entities;

public class Hour
{
    [Column("hour_id")]
    public int HourId { get; set; }
    public TimeOnly Start { get; set; }
    public int Length { get; set; }

    public List<Lesson> Lessons { get; set; } = [];
    
    public List<Substitution> Substitutions { get; set; } = [];
}