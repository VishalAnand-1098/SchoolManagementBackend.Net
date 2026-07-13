using SchoolManagement.Domain.Common;

namespace SchoolManagement.Domain.Entities;

public class ResultSubject : BaseEntity
{
    public Guid ExamResultId { get; set; }
    public Guid SubjectId { get; set; }
    public int MaxMarks { get; set; }
    public decimal? TheoryMarks { get; set; }
    public decimal? PracticalMarks { get; set; }
    public decimal ObtainedMarks { get; set; }
    public string? Grade { get; set; }

    public ExamResult ExamResult { get; set; } = null!;
    public Subject Subject { get; set; } = null!;
}
