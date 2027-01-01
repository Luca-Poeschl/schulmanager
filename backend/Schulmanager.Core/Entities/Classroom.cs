using System.ComponentModel.DataAnnotations.Schema;

namespace Schulmanager.Core.Entities;

public class Classroom
{
    [Column("classroom_id")]
    public int ClassroomId { get; set; }
    public int Number { get; set; }
    public string? Name { get; set; }

    public List<Lesson> Lessons { get; set; } = [];
    
    public List<Test> Tests { get; set; } = [];
    
    public List<Substitution> Substitutions { get; set; } = [];
}