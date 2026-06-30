using SchoolManagement.Domain.Common;
using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Domain.Entities;

public class AcademicClass : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public EntityStatus Status { get; set; } = EntityStatus.Active;

    public ICollection<Subject> Subjects { get; set; } = [];
    public ICollection<Student> Students { get; set; } = [];
}
