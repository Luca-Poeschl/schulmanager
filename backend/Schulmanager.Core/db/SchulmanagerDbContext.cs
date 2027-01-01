using Microsoft.EntityFrameworkCore;
using Schulmanager.Core.Entities;

namespace Schulmanager.Core.db;

public class SchulmanagerDbContext : DbContext
{
    public DbSet<Lesson> Lesson => Set<Lesson>();
    public DbSet<Hour> Hour => Set<Hour>();
    public DbSet<Subject> Subject => Set<Subject>();
    public DbSet<Classroom> Classroom => Set<Classroom>();
    public DbSet<Teacher> Teacher => Set<Teacher>();
    public DbSet<Student> Student => Set<Student>();
    public DbSet<User> User => Set<User>();
    public DbSet<Class> Class => Set<Class>();
    public DbSet<Test> Test => Set<Test>();
    public DbSet<Token> Token => Set<Token>();
    public DbSet<Appointment> Appointment => Set<Appointment>();
    public DbSet<AppointmentClass> AppointmentClass => Set<AppointmentClass>();
    public DbSet<AppointmentTeacher> AppointmentTeacher => Set<AppointmentTeacher>();
    public DbSet<Grade> Grade => Set<Grade>();
    public DbSet<SubjectClass> SubjectClass => Set<SubjectClass>();
    public DbSet<Timetable> Timetable => Set<Timetable>();
    public DbSet<Substitution> Substitution => Set<Substitution>();
    public DbSet<Administrator> Administrator => Set<Administrator>();
    public DbSet<Schoolyear> Schoolyear => Set<Schoolyear>();

    protected SchulmanagerDbContext()
    {
    }

    public SchulmanagerDbContext(DbContextOptions options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SchulmanagerDbContext).Assembly);

        // Conversion vom String der DB in Gruppen-Enum
        modelBuilder.Entity<Lesson>()
            .Property(s => s.Group)
            .HasConversion(
                v => v.ToString(),
                v => (Group)Enum.Parse(typeof(Group), v)
            );
        
        // Conversion vom String der DB in Gruppen-Enum
        modelBuilder.Entity<Substitution>()
            .Property(s => s.Group)
            .HasConversion(
                v => v.ToString(),
                v => (Group)Enum.Parse(typeof(Group), v)
            );
        
        // Conversion vom String der DB in Art-Enum
        modelBuilder.Entity<Test>()
            .Property(s => s.Type)
            .HasConversion(
                v => v.ToString(),
                v => (TestType)Enum.Parse(typeof(TestType), v)
            );
        
        // Conversion vom String der DB in Halbjahr-Enum
        modelBuilder.Entity<Test>()
            .Property(s => s.Semester)
            .HasConversion(
                v => v.ToString(),
                v => (Semester)Enum.Parse(typeof(Semester), v)
            );
        
        modelBuilder.Entity<Grade>()
            .Property(s => s.Semester)
            .HasConversion(
                v => v.ToString(),
                v => (Semester)Enum.Parse(typeof(Semester), v)
            );
        
        // Conversion vom String der DB in Role-Enum
        modelBuilder.Entity<User>()
            .Property(s => s.Role)
            .HasConversion(
                v => v.ToString(),
                v => (UserRole)Enum.Parse(typeof(UserRole), v)
            );
    }
}