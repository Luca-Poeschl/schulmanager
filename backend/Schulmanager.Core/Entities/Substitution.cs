using System.ComponentModel.DataAnnotations.Schema;

namespace Schulmanager.Core.Entities;

public class Substitution
{
    [Column("substitution_id")]
    public int SubstitutionId { get; set; }
    
    public DateOnly Date { get; set; }
    
    public Group Group { get; set; }
    
    [Column("subject_id")]
    public int SubjectId { get; set; }
    public Subject Subject { get; set; } = null!;
    
    [Column("class_id")]
    public int ClassId { get; set; }
    public Class Class { get; set; } = null!;

    [Column("classroom_id")]
    public int ClassroomId { get; set; }
    public Classroom Classroom { get; set; } = null!;
    
    [Column("teacher_id")]
    public int TeacherId { get; set; }
    public Teacher Teacher { get; set; } = null!;

    [Column("hour_id")]
    public int HourId { get; set; }
    public Hour Hour { get; set; } = null!;
}