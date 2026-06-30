using SchoolManagement.Domain.Common;
using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Domain.Entities;

public class Subject : BaseEntity
{
    public Guid ClassId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int MaxMarks { get; set; } = 100;
    public EntityStatus Status { get; set; } = EntityStatus.Active;

    public AcademicClass Class { get; set; } = null!;
}
