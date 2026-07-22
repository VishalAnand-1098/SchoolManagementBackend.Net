using SchoolManagement.Domain.Common;

namespace SchoolManagement.Domain.Entities;

public class StudentSubject : BaseEntity
{
    public Guid StudentId { get; set; }
    public Guid SubjectId { get; set; }

    public Student Student { get; set; } = null!;
    public Subject Subject { get; set; } = null!;
}
