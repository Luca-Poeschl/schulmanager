using System.ComponentModel.DataAnnotations.Schema;

namespace Schulmanager.Core.Entities;

public class Class
{
    [Column("class_id")]
    public int ClassId { get; set; }
    public required string Name { get; set; }
    
    public List<Test> Tests { get; set; } = [];
    
    public List<Student> Students { get; set; } = [];
    
    public List<SubjectClass> SubjectClasses { get; set; } = [];
    
    public List<AppointmentClass> AppointmentClasses { get; set; } = [];
    
    public List<Timetable> Timetables { get; set; } = [];
    
    public List<Substitution> Substitutions { get; set; } = [];
}