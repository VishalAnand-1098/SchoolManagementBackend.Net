using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Domain.Entities;

public class CmsDownload : Common.BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string FileUrl { get; set; } = string.Empty;
    public string FileType { get; set; } = "PDF";
    public DownloadCategory Category { get; set; } = DownloadCategory.General;
    public bool IsPublished { get; set; } = true;
    public int DisplayOrder { get; set; }
}
