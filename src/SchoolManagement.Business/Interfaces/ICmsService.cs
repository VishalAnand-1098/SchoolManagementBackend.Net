using SchoolManagement.Business.DTOs.Cms;
using SchoolManagement.Business.DTOs.Common;
using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Business.Interfaces;

public interface ICmsService
{
    // Public
    Task<PublicHomeDto> GetHomeAsync(CancellationToken cancellationToken = default);
    Task<PublicMenuDto> GetMenuAsync(CancellationToken cancellationToken = default);
    Task<CmsPageDto?> GetPublishedPageBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CmsNewsDto>> GetPublishedNewsAsync(int count = 10, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CmsNoticeDto>> GetPublishedNoticesAsync(NoticeTypeFilter? type, int count = 20, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CmsDownloadDto>> GetPublishedDownloadsAsync(DownloadCategory? category, CancellationToken cancellationToken = default);
    Task<Dictionary<string, string>> GetPublicSettingsAsync(CancellationToken cancellationToken = default);
    Task SubmitContactAsync(SubmitContactDto dto, CancellationToken cancellationToken = default);

    // Admin - Pages
    Task<PagedResult<CmsPageDto>> GetPagesAsync(PaginationParams pagination, CancellationToken cancellationToken = default);
    Task<CmsPageDto> GetPageByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<CmsPageDto> CreatePageAsync(CreateUpdateCmsPageDto dto, CancellationToken cancellationToken = default);
    Task<CmsPageDto> UpdatePageAsync(Guid id, CreateUpdateCmsPageDto dto, CancellationToken cancellationToken = default);
    Task DeletePageAsync(Guid id, CancellationToken cancellationToken = default);
    Task ReorderPagesAsync(IEnumerable<ReorderItemDto> items, CancellationToken cancellationToken = default);

    // Admin - Sliders
    Task<IReadOnlyList<CmsSliderDto>> GetSlidersAsync(CancellationToken cancellationToken = default);
    Task<CmsSliderDto> CreateSliderAsync(CreateUpdateCmsSliderDto dto, CancellationToken cancellationToken = default);
    Task<CmsSliderDto> UpdateSliderAsync(Guid id, CreateUpdateCmsSliderDto dto, CancellationToken cancellationToken = default);
    Task DeleteSliderAsync(Guid id, CancellationToken cancellationToken = default);

    // Admin - News
    Task<PagedResult<CmsNewsDto>> GetNewsAdminAsync(PaginationParams pagination, CancellationToken cancellationToken = default);
    Task<CmsNewsDto> CreateNewsAsync(CreateUpdateCmsNewsDto dto, CancellationToken cancellationToken = default);
    Task<CmsNewsDto> UpdateNewsAsync(Guid id, CreateUpdateCmsNewsDto dto, CancellationToken cancellationToken = default);
    Task DeleteNewsAsync(Guid id, CancellationToken cancellationToken = default);

    // Admin - Notices
    Task<PagedResult<CmsNoticeDto>> GetNoticesAdminAsync(PaginationParams pagination, CancellationToken cancellationToken = default);
    Task<CmsNoticeDto> CreateNoticeAsync(CreateUpdateCmsNoticeDto dto, CancellationToken cancellationToken = default);
    Task<CmsNoticeDto> UpdateNoticeAsync(Guid id, CreateUpdateCmsNoticeDto dto, CancellationToken cancellationToken = default);
    Task DeleteNoticeAsync(Guid id, CancellationToken cancellationToken = default);

    // Admin - Downloads
    Task<PagedResult<CmsDownloadDto>> GetDownloadsAdminAsync(PaginationParams pagination, CancellationToken cancellationToken = default);
    Task<CmsDownloadDto> CreateDownloadAsync(CreateUpdateCmsDownloadDto dto, CancellationToken cancellationToken = default);
    Task<CmsDownloadDto> UpdateDownloadAsync(Guid id, CreateUpdateCmsDownloadDto dto, CancellationToken cancellationToken = default);
    Task DeleteDownloadAsync(Guid id, CancellationToken cancellationToken = default);

    // Admin - Settings & Contact
    Task<Dictionary<string, string>> GetSettingsAsync(CancellationToken cancellationToken = default);
    Task UpdateSettingsAsync(UpdateSiteSettingsDto dto, CancellationToken cancellationToken = default);
    Task<PagedResult<ContactMessageDto>> GetContactMessagesAsync(PaginationParams pagination, CancellationToken cancellationToken = default);
    Task MarkContactReadAsync(Guid id, CancellationToken cancellationToken = default);
}

public enum NoticeTypeFilter
{
    PublicNotice,
    NoticeBoard
}
