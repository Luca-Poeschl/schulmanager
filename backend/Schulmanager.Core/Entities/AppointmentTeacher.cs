using System.ComponentModel.DataAnnotations.Schema;

namespace Schulmanager.Core.Entities;

public class AppointmentTeacher
{
    [Column("appointment_id")] public int AppointmentId { get; set; }

    public Appointment Appointment { get; set; } = null!;

    [Column("teacher_id")] public int TeacherId { get; set; }

    public Teacher Teacher { get; set; } = null!;
}