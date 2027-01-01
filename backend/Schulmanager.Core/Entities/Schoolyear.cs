using System.ComponentModel.DataAnnotations.Schema;

namespace Schulmanager.Core.Entities;

public class Schoolyear
{
    [Column("schoolyear_id")]
    public int SchoolyearId { get; set; }
    
    public required string Description { get; set; }
    
    [Column("grading_deadline_semester1")]
    public DateOnly GradingDeadlineSemester1 { get; set; }
    
    [Column("grading_deadline_semester2")]
    public DateOnly GradingDeadlineSemester2 { get; set; }

    public List<SubjectClass> SubjectClasses { get; set; } = [];
    
    public List<Test> Tests { get; set; } = [];
}