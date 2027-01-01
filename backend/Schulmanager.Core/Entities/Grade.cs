using System.ComponentModel.DataAnnotations.Schema;

namespace Schulmanager.Core.Entities;

public class Grade
{
    [Column("student_id")] public int StudentId { get; set; }

    public Student Student { get; set; } = null!;

    [Column("test_id")] public int TestId { get; set; }

    public Test Test { get; set; } = null!;

    private int _result = 1;
    public int Result
    {
        get { return _result; }
        set
        {
            if(value > 6 || value < 1) throw new ArgumentOutOfRangeException(nameof(value), "Die Note muss zwischen 1 und 6 liegen!");
            _result = value;
        }
    }

    public Semester Semester { get; set; }
}