using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Domain.Entities;

public class CmsNotice : Common.BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public NoticeType NoticeType { get; set; } = NoticeType.PublicNotice;
    public DateTime PublishDate { get; set; } = DateTime.UtcNow;
    public DateTime? ExpiryDate { get; set; }
    public bool IsPublished { get; set; } = true;
}
