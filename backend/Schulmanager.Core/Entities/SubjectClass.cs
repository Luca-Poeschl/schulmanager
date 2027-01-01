using System.ComponentModel.DataAnnotations.Schema;

namespace Schulmanager.Core.Entities;

public class SubjectClass
{
    [Column("class_id")]
    public int ClassId { get; set; }
    public Class Class { get; set; } = null!;

    [Column("subject_id")]
    public int SubjectId { get; set; }
    public Subject Subject { get; set; } = null!;
    
    [Column("schoolyear_id")]
    public int SchoolyearId { get; set; }
    public Schoolyear Schoolyear { get; set; } = null!;
    
    [Column("subject_group_id")]
    public int? SubjectGroupId { get; set; }
    public SubjectGroup SubjectGroup { get; set; } = null!;
}