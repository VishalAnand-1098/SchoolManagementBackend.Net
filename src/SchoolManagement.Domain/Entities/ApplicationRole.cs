using SchoolManagement.Domain.Common;

namespace SchoolManagement.Domain.Entities;

public class ApplicationRole : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public ICollection<ApplicationUserRole> UserRoles { get; set; } = [];
}
