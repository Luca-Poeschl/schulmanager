using System.ComponentModel.DataAnnotations.Schema;

namespace Schulmanager.Core.Entities;

public class SubjectGroup
{
    [Column("subject_group_id")]
    public int SubjectGroupId { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    
    public List<SubjectClass> SubjectClasses { get; set; } = [];
}