using SchoolManagement.Domain.Common;

namespace SchoolManagement.Domain.Entities;

public class AdmitCard : BaseEntity
{
    public Guid StudentId { get; set; }
    public Guid SessionId { get; set; }
    public string? HallTicketNo { get; set; }
    public string? ExamCenter { get; set; }
    public string? ExamCenterCode { get; set; }
    public string? ExamCenterAddress { get; set; }
    public DateOnly? ExamDate { get; set; }
    public string? Instructions { get; set; }
    public bool IsPublished { get; set; }
    public DateTime? PublishedDate { get; set; }

    public Student Student { get; set; } = null!;
    public AcademicSession Session { get; set; } = null!;
}
