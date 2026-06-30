using SchoolManagement.Domain.Common;

namespace SchoolManagement.Domain.Entities;

public class ExamResult : BaseEntity
{
    public Guid StudentId { get; set; }
    public Guid SessionId { get; set; }
    public decimal TotalMarks { get; set; }
    public decimal ObtainedMarks { get; set; }
    public decimal Percentage { get; set; }
    public string? Division { get; set; }
    public string ResultStatus { get; set; } = "Pass";
    public bool IsPublished { get; set; }
    public DateTime? PublishedDate { get; set; }

    public Student Student { get; set; } = null!;
    public AcademicSession Session { get; set; } = null!;
    public ICollection<ResultSubject> Subjects { get; set; } = [];
}
