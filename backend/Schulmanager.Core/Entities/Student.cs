using System.ComponentModel.DataAnnotations.Schema;

namespace Schulmanager.Core.Entities;

public class Student
{
    [Column("student_id")]
    public int StudentId { get; set; }
    
    [Column("class_id")]
    public int ClassId { get; set; }

    public Class Class { get; set; } = null!;
    
    [Column("user_id")]
    public int UserId { get; set; }

    public User User { get; set; } = null!;
    
    public List<Grade> Grades { get; set; } = [];
}