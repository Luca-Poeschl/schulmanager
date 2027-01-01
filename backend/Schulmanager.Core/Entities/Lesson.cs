using System.ComponentModel.DataAnnotations.Schema;

namespace Schulmanager.Core.Entities;

public class Lesson
{
    [Column("lesson_id")]
    public int LessonId { get; set; }
    
    public int Day { get; set; }
    
    public Group Group { get; set; }
    
    [Column("subject_id")]
    public int SubjectId { get; set; }
    public Subject Subject { get; set; } = null!;

    [Column("classroom_id")]
    public int ClassroomId { get; set; }
    public Classroom Classroom { get; set; } = null!;
    
    [Column("teacher_id")]
    public int TeacherId { get; set; }
    public Teacher Teacher { get; set; } = null!;

    [Column("hour_id")]
    public int HourId { get; set; }
    public Hour Hour { get; set; } = null!;
    
    [Column("timetable_id")]
    public int TimetableId { get; set; }
    public Timetable Timetable { get; set; } = null!;
}