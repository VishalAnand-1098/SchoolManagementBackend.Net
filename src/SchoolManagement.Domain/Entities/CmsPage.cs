using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Domain.Entities;

public class CmsPage : Common.BaseEntity
{
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public string Content { get; set; } = string.Empty;
    public MenuGroup MenuGroup { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsPublished { get; set; } = true;
    public string? MetaDescription { get; set; }
}
