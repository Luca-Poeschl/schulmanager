using System.ComponentModel.DataAnnotations.Schema;

namespace Schulmanager.Core.Entities;

public class Timetable
{
    [Column("timetable_id")]
    public int TimetableId { get; set; }
    
    [Column("valid_from")]
    public DateOnly ValidFrom { get; set; }

    [Column("class_id")]
    public int ClassId { get; set; }
    public Class Class { get; set; } = null!;
    
    public List<Lesson> Lessons { get; set; } = [];
}