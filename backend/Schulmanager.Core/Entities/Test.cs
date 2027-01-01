using System.ComponentModel.DataAnnotations.Schema;

namespace Schulmanager.Core.Entities;

public class Test
{
    [Column("test_id")]
    public int TestId { get; set; }
    public DateOnly? Date { get; set; }
    public TestType Type { get; set; }
    public TimeOnly? From { get; set; }
    public TimeOnly? To { get; set; }
    public Semester Semester { get; set; }
    
    [Column("subject_id")]
    public int SubjectId { get; set; }
    public Subject Subject { get; set; } = null!;
    
    [Column("class_id")]
    public int ClassId { get; set; }
    public Class Class { get; set; } = null!;
    
    [Column("teacher_id")]
    public int TeacherId { get; set; }
    public Teacher Teacher { get; set; } = null!;
    
    
    [Column("classroom_id")]
    public int? ClassroomId { get; set; }
    public Classroom? Classroom { get; set; }
    
    [Column("schoolyear_id")]
    public int? SchoolyearId { get; set; }
    public Schoolyear Schoolyear { get; set; } = null!;
    
    public List<Grade> Grades { get; set; } = [];
}