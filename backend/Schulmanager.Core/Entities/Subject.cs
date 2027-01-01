using System.ComponentModel.DataAnnotations.Schema;

namespace Schulmanager.Core.Entities;

public class Subject
{
    [Column("subject_id")]
    public int SubjectId { get; set; }
    public required string Name { get; set; }
    public required string Abbreviation { get; set; }
    public required string Color { get; set; }

    public List<Lesson> Lessons { get; set; } = [];
    
    public List<Test> Tests { get; set; } = [];
    
    public List<SubjectClass> SubjectClasses { get; set; } = [];
    
    public List<Substitution> Substitutions { get; set; } = [];
}