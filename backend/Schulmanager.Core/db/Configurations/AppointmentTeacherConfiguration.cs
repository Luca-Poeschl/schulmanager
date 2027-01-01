using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Schulmanager.Core.Entities;

namespace Schulmanager.Core.db.Configurations;

public class AppointmentTeacherConfiguration : IEntityTypeConfiguration<AppointmentTeacher>
{
    public void Configure(EntityTypeBuilder<AppointmentTeacher> builder)
    {
        builder.ToTable("Appointment_Teacher");
        builder.HasKey(f => new { f.AppointmentId, f.TeacherId });
        
        builder
            .HasOne(f => f.Teacher)
            .WithMany(f => f.AppointmentTeachers)
            .HasForeignKey(f => f.TeacherId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(f => f.Appointment)
            .WithMany(k => k.AppointmentTeachers)
            .HasForeignKey(f => f.AppointmentId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}