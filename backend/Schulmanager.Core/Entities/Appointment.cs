using System.ComponentModel.DataAnnotations.Schema;

namespace Schulmanager.Core.Entities;

public class Appointment
{
    
    [Column("appointment_id")]
    public int AppointmentId { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly From { get; set; }
    public TimeOnly To { get; set; }
    public bool Everyone { get; set; }
    
    public List<AppointmentClass> AppointmentClasses { get; set; } = [];
    public List<AppointmentTeacher> AppointmentTeachers { get; set; } = [];
}