using SchoolManagement.Domain.Common;
using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Domain.Entities;

public class School : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string District { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string? ContactPhone { get; set; }
    public string? ContactEmail { get; set; }
    public string? LogoUrl { get; set; }
    public string? DirectorName { get; set; }
    public string? DirectorPhotoUrl { get; set; }
    public string? DirectorPan { get; set; }
    public EntityStatus Status { get; set; } = EntityStatus.Active;

    public ICollection<Student> Students { get; set; } = [];
}
