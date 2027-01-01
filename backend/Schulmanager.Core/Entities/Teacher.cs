using System.ComponentModel.DataAnnotations.Schema;

namespace Schulmanager.Core.Entities;

public class Teacher
{
    [Column("teacher_id")]
    public int TeacherId { get; set; }
    public required string Abbreviation { get; set; }
    
    [Column("user_id")]
    public int UserId { get; set; }

    public User User { get; set; } = null!;
    
    public List<Lesson> Lessons { get; set; } = [];
    
    public List<Test> Tests { get; set; } = [];
    
    public List<Substitution> Substitutions { get; set; } = [];
    
    public List<AppointmentTeacher> AppointmentTeachers { get; set; } = [];
}