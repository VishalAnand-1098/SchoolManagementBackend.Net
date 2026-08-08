using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Business.DTOs.Cms;

public class CmsPageDto
{
    public Guid Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public string Content { get; set; } = string.Empty;
    public MenuGroup MenuGroup { get; set; }
    public string MenuGroupName => MenuGroup.ToString();
    public int DisplayOrder { get; set; }
    public bool IsPublished { get; set; }
    public string? MetaDescription { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
}

public class CreateUpdateCmsPageDto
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

public class CmsSliderDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Subtitle { get; set; }
    public string? ImageUrl { get; set; }
    public string? ButtonText { get; set; }
    public string? ButtonLink { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsPublished { get; set; }
}

public class CreateUpdateCmsSliderDto
{
    public string Title { get; set; } = string.Empty;
    public string? Subtitle { get; set; }
    public string? ImageUrl { get; set; }
    public string? ButtonText { get; set; }
    public string? ButtonLink { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsPublished { get; set; } = true;
}

public class CmsNewsDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public DateTime PublishDate { get; set; }
    public bool IsPublished { get; set; }
}

public class CreateUpdateCmsNewsDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public DateTime PublishDate { get; set; } = DateTime.UtcNow;
    public bool IsPublished { get; set; } = true;
}

public class CmsNoticeDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public NoticeType NoticeType { get; set; }
    public string NoticeTypeName => NoticeType.ToString();
    public DateTime PublishDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public bool IsPublished { get; set; }
}

public class CreateUpdateCmsNoticeDto
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public NoticeType NoticeType { get; set; } = NoticeType.PublicNotice;
    public DateTime PublishDate { get; set; } = DateTime.UtcNow;
    public DateTime? ExpiryDate { get; set; }
    public bool IsPublished { get; set; } = true;
}

public class CmsDownloadDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string FileUrl { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
    public DownloadCategory Category { get; set; }
    public string CategoryName => Category.ToString();
    public bool IsPublished { get; set; }
    public int DisplayOrder { get; set; }
}

public class CreateUpdateCmsDownloadDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string FileUrl { get; set; } = string.Empty;
    public string FileType { get; set; } = "PDF";
    public DownloadCategory Category { get; set; } = DownloadCategory.General;
    public bool IsPublished { get; set; } = true;
    public int DisplayOrder { get; set; }
}

public class SiteSettingDto
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}

public class UpdateSiteSettingsDto
{
    public Dictionary<string, string> Settings { get; set; } = new();
}

public class ContactMessageDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedDate { get; set; }
}

public class SubmitContactDto
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

public class MenuItemDto
{
    public string Label { get; set; } = string.Empty;
    public string Route { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
}

public class MenuGroupDto
{
    public string Label { get; set; } = string.Empty;
    public List<MenuItemDto> Items { get; set; } = [];
}

public class PublicMenuDto
{
    public List<MenuItemDto> TopLevel { get; set; } = [];
    public MenuGroupDto AboutUs { get; set; } = new() { Label = "About Us" };
    public MenuGroupDto Programmes { get; set; } = new() { Label = "Programmes" };
    public MenuGroupDto Counselling { get; set; } = new() { Label = "Counselling" };
    public MenuGroupDto AccreditedInstitution { get; set; } = new() { Label = "Accredited Institution" };
    public MenuGroupDto Download { get; set; } = new() { Label = "Download" };
    public MenuGroupDto QuickLinks { get; set; } = new() { Label = "Quick Links" };
}

public class PublicHomeDto
{
    public List<CmsSliderDto> Sliders { get; set; } = [];
    public List<CmsNewsDto> LatestNews { get; set; } = [];
    public List<CmsNoticeDto> LatestNotices { get; set; } = [];
    public Dictionary<string, string> Settings { get; set; } = new();
}

public class ReorderItemDto
{
    public Guid Id { get; set; }
    public int DisplayOrder { get; set; }
}
