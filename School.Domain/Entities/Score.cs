using System;

namespace School.Domain.Entities;

public class Score
{
    public int Id {get; set; }
    public int EnrollmentId {get; set; }
    public int ScoreValue {get; set; }
    public bool Approved {get; set; }
    public Enrollment Enrollment {get; set; }
}
