using System.ComponentModel.DataAnnotations.Schema;

namespace Schulmanager.Core.Entities;

public class AppointmentClass
{
    [Column("appointment_id")]
    public int AppointmentId { get; set; }

    public Appointment Appointment { get; set; } = null!;
    
    [Column("class_id")]
    public int ClassId { get; set; }

    public Class Class { get; set; } = null!;
}