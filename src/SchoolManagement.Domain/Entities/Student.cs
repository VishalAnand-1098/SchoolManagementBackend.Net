using SchoolManagement.Domain.Common;
using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Domain.Entities;

public class Student : BaseEntity
{
    public string EnrollmentNo { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? FatherName { get; set; }
    public string? MotherName { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? Nationality { get; set; } = "INDIAN";
    public string? PhotoUrl { get; set; }
    public Guid SchoolId { get; set; }
    public Guid ClassId { get; set; }
    public Guid SessionId { get; set; }
    public EntityStatus Status { get; set; } = EntityStatus.Active;

    public School School { get; set; } = null!;
    public AcademicClass Class { get; set; } = null!;
    public AcademicSession Session { get; set; } = null!;
    public AdmitCard? AdmitCard { get; set; }
    public ExamResult? ExamResult { get; set; }
}
