using System;

namespace School.Domain.Entities;

public class Enrollment
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int SchoolClassId { get; set; }
    public DateTime DateEnrollment { get; set; }
    public DateTime DateExpiration { get; set; }
    public bool Active { get; set; }

    public ICollection<Score> Scores { get; set; }
    public User User { get; set; }
    public SchoolClass SchoolClass { get; set; }

}
