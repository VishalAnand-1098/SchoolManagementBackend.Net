using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Business.DTOs.Cms;
using SchoolManagement.Business.DTOs.Common;
using SchoolManagement.Business.Interfaces;
using SchoolManagement.Domain.Entities;
using SchoolManagement.Domain.Enums;
using SchoolManagement.Domain.Exceptions;
using SchoolManagement.Domain.Interfaces;

namespace SchoolManagement.Business.Services;

public class CmsService(IUnitOfWork unitOfWork, IMapper mapper) : ICmsService
{
    public async Task<PublicHomeDto> GetHomeAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var sliders = await unitOfWork.Repository<CmsSlider>().Query()
            .Where(s => s.IsPublished)
            .OrderBy(s => s.DisplayOrder)
            .Take(5)
            .ToListAsync(cancellationToken);

        var news = await unitOfWork.Repository<CmsNews>().Query()
            .Where(n => n.IsPublished && n.PublishDate <= now)
            .OrderByDescending(n => n.PublishDate)
            .Take(5)
            .ToListAsync(cancellationToken);

        var notices = await unitOfWork.Repository<CmsNotice>().Query()
            .Where(n => n.IsPublished && n.PublishDate <= now &&
                        (n.ExpiryDate == null || n.ExpiryDate >= now))
            .OrderByDescending(n => n.PublishDate)
            .Take(5)
            .ToListAsync(cancellationToken);

        return new PublicHomeDto
        {
            Sliders = mapper.Map<List<CmsSliderDto>>(sliders),
            LatestNews = mapper.Map<List<CmsNewsDto>>(news),
            LatestNotices = mapper.Map<List<CmsNoticeDto>>(notices),
            Settings = await GetPublicSettingsAsync(cancellationToken)
        };
    }

    public async Task<PublicMenuDto> GetMenuAsync(CancellationToken cancellationToken = default)
    {
        var pages = await unitOfWork.Repository<CmsPage>().Query()
            .Where(p => p.IsPublished)
            .OrderBy(p => p.DisplayOrder)
            .ToListAsync(cancellationToken);

        return new PublicMenuDto
        {
            TopLevel = MapMenuItems(pages, MenuGroup.TopLevel),
            AboutUs = new MenuGroupDto
            {
                Label = "About Us",
                Items = MapMenuItems(pages, MenuGroup.AboutUs)
            },
            Programmes = new MenuGroupDto
            {
                Label = "Programmes",
                Items = MapMenuItems(pages, MenuGroup.Programmes)
            },
            Counselling = new MenuGroupDto
            {
                Label = "Counselling",
                Items = MapMenuItems(pages, MenuGroup.Counselling)
            },
            AccreditedInstitution = new MenuGroupDto
            {
                Label = "Accredited Institution",
                Items = MapMenuItems(pages, MenuGroup.AccreditedInstitution)
            },
            Download = new MenuGroupDto
            {
                Label = "Download",
                Items = MapMenuItems(pages, MenuGroup.Download)
            },
            QuickLinks = new MenuGroupDto
            {
                Label = "Quick Links",
                Items = MapMenuItems(pages, MenuGroup.QuickLinks)
            }
        };
    }

    public async Task<CmsPageDto?> GetPublishedPageBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        var page = await unitOfWork.Repository<CmsPage>().Query()
            .FirstOrDefaultAsync(p => p.Slug == slug && p.IsPublished, cancellationToken);
        return page is null ? null : mapper.Map<CmsPageDto>(page);
    }

    public async Task<IReadOnlyList<CmsNewsDto>> GetPublishedNewsAsync(int count = 10, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var items = await unitOfWork.Repository<CmsNews>().Query()
            .Where(n => n.IsPublished && n.PublishDate <= now)
            .OrderByDescending(n => n.PublishDate)
            .Take(count)
            .ToListAsync(cancellationToken);
        return mapper.Map<List<CmsNewsDto>>(items);
    }

    public async Task<IReadOnlyList<CmsNoticeDto>> GetPublishedNoticesAsync(
        NoticeTypeFilter? type, int count = 20, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var query = unitOfWork.Repository<CmsNotice>().Query()
            .Where(n => n.IsPublished && n.PublishDate <= now &&
                        (n.ExpiryDate == null || n.ExpiryDate >= now));

        if (type.HasValue)
        {
            var noticeType = type == NoticeTypeFilter.PublicNotice
                ? NoticeType.PublicNotice
                : NoticeType.NoticeBoard;
            query = query.Where(n => n.NoticeType == noticeType);
        }

        var items = await query.OrderByDescending(n => n.PublishDate).Take(count).ToListAsync(cancellationToken);
        return mapper.Map<List<CmsNoticeDto>>(items);
    }

    public async Task<IReadOnlyList<CmsDownloadDto>> GetPublishedDownloadsAsync(
        DownloadCategory? category, CancellationToken cancellationToken = default)
    {
        var query = unitOfWork.Repository<CmsDownload>().Query().Where(d => d.IsPublished);
        if (category.HasValue)
            query = query.Where(d => d.Category == category.Value);

        var items = await query.OrderBy(d => d.DisplayOrder).ToListAsync(cancellationToken);
        return mapper.Map<List<CmsDownloadDto>>(items);
    }

    public async Task<Dictionary<string, string>> GetPublicSettingsAsync(CancellationToken cancellationToken = default)
        => await GetSettingsAsync(cancellationToken);

    public async Task SubmitContactAsync(SubmitContactDto dto, CancellationToken cancellationToken = default)
    {
        var message = mapper.Map<ContactMessage>(dto);
        await unitOfWork.Repository<ContactMessage>().AddAsync(message, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<PagedResult<CmsPageDto>> GetPagesAsync(PaginationParams pagination, CancellationToken cancellationToken = default)
    {
        var query = unitOfWork.Repository<CmsPage>().Query();
        if (!string.IsNullOrWhiteSpace(pagination.Search))
        {
            var search = pagination.Search.ToLower();
            query = query.Where(p => p.Title.ToLower().Contains(search) || p.Slug.ToLower().Contains(search));
        }

        query = ApplySort(query, pagination, p => p.DisplayOrder);
        return await ToPagedAsync(query, pagination, mapper.Map<List<CmsPageDto>>, cancellationToken);
    }

    public async Task<CmsPageDto> GetPageByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var page = await unitOfWork.Repository<CmsPage>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Page not found.");
        return mapper.Map<CmsPageDto>(page);
    }

    public async Task<CmsPageDto> CreatePageAsync(CreateUpdateCmsPageDto dto, CancellationToken cancellationToken = default)
    {
        await EnsureUniqueSlugAsync(dto.Slug, null, cancellationToken);
        var page = mapper.Map<CmsPage>(dto);
        page.Slug = dto.Slug.Trim().ToLowerInvariant();
        await unitOfWork.Repository<CmsPage>().AddAsync(page, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<CmsPageDto>(page);
    }

    public async Task<CmsPageDto> UpdatePageAsync(Guid id, CreateUpdateCmsPageDto dto, CancellationToken cancellationToken = default)
    {
        var page = await unitOfWork.Repository<CmsPage>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Page not found.");
        await EnsureUniqueSlugAsync(dto.Slug, id, cancellationToken);
        mapper.Map(dto, page);
        page.Slug = dto.Slug.Trim().ToLowerInvariant();
        unitOfWork.Repository<CmsPage>().Update(page);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<CmsPageDto>(page);
    }

    public async Task DeletePageAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var page = await unitOfWork.Repository<CmsPage>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Page not found.");
        unitOfWork.Repository<CmsPage>().Remove(page);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task ReorderPagesAsync(IEnumerable<ReorderItemDto> items, CancellationToken cancellationToken = default)
    {
        foreach (var item in items)
        {
            var page = await unitOfWork.Repository<CmsPage>().GetByIdAsync(item.Id, cancellationToken);
            if (page is null) continue;
            page.DisplayOrder = item.DisplayOrder;
            unitOfWork.Repository<CmsPage>().Update(page);
        }
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CmsSliderDto>> GetSlidersAsync(CancellationToken cancellationToken = default)
    {
        var items = await unitOfWork.Repository<CmsSlider>().Query()
            .OrderBy(s => s.DisplayOrder).ToListAsync(cancellationToken);
        return mapper.Map<List<CmsSliderDto>>(items);
    }

    public async Task<CmsSliderDto> CreateSliderAsync(CreateUpdateCmsSliderDto dto, CancellationToken cancellationToken = default)
    {
        var slider = mapper.Map<CmsSlider>(dto);
        await unitOfWork.Repository<CmsSlider>().AddAsync(slider, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<CmsSliderDto>(slider);
    }

    public async Task<CmsSliderDto> UpdateSliderAsync(Guid id, CreateUpdateCmsSliderDto dto, CancellationToken cancellationToken = default)
    {
        var slider = await unitOfWork.Repository<CmsSlider>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Slider not found.");
        mapper.Map(dto, slider);
        unitOfWork.Repository<CmsSlider>().Update(slider);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<CmsSliderDto>(slider);
    }

    public async Task DeleteSliderAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var slider = await unitOfWork.Repository<CmsSlider>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Slider not found.");
        unitOfWork.Repository<CmsSlider>().Remove(slider);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<PagedResult<CmsNewsDto>> GetNewsAdminAsync(PaginationParams pagination, CancellationToken cancellationToken = default)
    {
        var query = unitOfWork.Repository<CmsNews>().Query();
        if (!string.IsNullOrWhiteSpace(pagination.Search))
        {
            var search = pagination.Search.ToLower();
            query = query.Where(n => n.Title.ToLower().Contains(search));
        }
        query = ApplySort(query, pagination, n => n.PublishDate, descending: true);
        return await ToPagedAsync(query, pagination, mapper.Map<List<CmsNewsDto>>, cancellationToken);
    }

    public async Task<CmsNewsDto> CreateNewsAsync(CreateUpdateCmsNewsDto dto, CancellationToken cancellationToken = default)
    {
        var news = mapper.Map<CmsNews>(dto);
        await unitOfWork.Repository<CmsNews>().AddAsync(news, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<CmsNewsDto>(news);
    }

    public async Task<CmsNewsDto> UpdateNewsAsync(Guid id, CreateUpdateCmsNewsDto dto, CancellationToken cancellationToken = default)
    {
        var news = await unitOfWork.Repository<CmsNews>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("News not found.");
        mapper.Map(dto, news);
        unitOfWork.Repository<CmsNews>().Update(news);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<CmsNewsDto>(news);
    }

    public async Task DeleteNewsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var news = await unitOfWork.Repository<CmsNews>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("News not found.");
        unitOfWork.Repository<CmsNews>().Remove(news);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<PagedResult<CmsNoticeDto>> GetNoticesAdminAsync(PaginationParams pagination, CancellationToken cancellationToken = default)
    {
        var query = unitOfWork.Repository<CmsNotice>().Query();
        if (!string.IsNullOrWhiteSpace(pagination.Search))
        {
            var search = pagination.Search.ToLower();
            query = query.Where(n => n.Title.ToLower().Contains(search));
        }
        query = ApplySort(query, pagination, n => n.PublishDate, descending: true);
        return await ToPagedAsync(query, pagination, mapper.Map<List<CmsNoticeDto>>, cancellationToken);
    }

    public async Task<CmsNoticeDto> CreateNoticeAsync(CreateUpdateCmsNoticeDto dto, CancellationToken cancellationToken = default)
    {
        var notice = mapper.Map<CmsNotice>(dto);
        await unitOfWork.Repository<CmsNotice>().AddAsync(notice, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<CmsNoticeDto>(notice);
    }

    public async Task<CmsNoticeDto> UpdateNoticeAsync(Guid id, CreateUpdateCmsNoticeDto dto, CancellationToken cancellationToken = default)
    {
        var notice = await unitOfWork.Repository<CmsNotice>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Notice not found.");
        mapper.Map(dto, notice);
        unitOfWork.Repository<CmsNotice>().Update(notice);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<CmsNoticeDto>(notice);
    }

    public async Task DeleteNoticeAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var notice = await unitOfWork.Repository<CmsNotice>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Notice not found.");
        unitOfWork.Repository<CmsNotice>().Remove(notice);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<PagedResult<CmsDownloadDto>> GetDownloadsAdminAsync(PaginationParams pagination, CancellationToken cancellationToken = default)
    {
        var query = unitOfWork.Repository<CmsDownload>().Query();
        if (!string.IsNullOrWhiteSpace(pagination.Search))
        {
            var search = pagination.Search.ToLower();
            query = query.Where(d => d.Title.ToLower().Contains(search));
        }
        query = ApplySort(query, pagination, d => d.DisplayOrder);
        return await ToPagedAsync(query, pagination, mapper.Map<List<CmsDownloadDto>>, cancellationToken);
    }

    public async Task<CmsDownloadDto> CreateDownloadAsync(CreateUpdateCmsDownloadDto dto, CancellationToken cancellationToken = default)
    {
        var download = mapper.Map<CmsDownload>(dto);
        await unitOfWork.Repository<CmsDownload>().AddAsync(download, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<CmsDownloadDto>(download);
    }

    public async Task<CmsDownloadDto> UpdateDownloadAsync(Guid id, CreateUpdateCmsDownloadDto dto, CancellationToken cancellationToken = default)
    {
        var download = await unitOfWork.Repository<CmsDownload>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Download not found.");
        mapper.Map(dto, download);
        unitOfWork.Repository<CmsDownload>().Update(download);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<CmsDownloadDto>(download);
    }

    public async Task DeleteDownloadAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var download = await unitOfWork.Repository<CmsDownload>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Download not found.");
        unitOfWork.Repository<CmsDownload>().Remove(download);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<Dictionary<string, string>> GetSettingsAsync(CancellationToken cancellationToken = default)
    {
        var settings = await unitOfWork.Repository<SiteSetting>().Query().ToListAsync(cancellationToken);
        return settings.ToDictionary(s => s.Key, s => s.Value);
    }

    public async Task UpdateSettingsAsync(UpdateSiteSettingsDto dto, CancellationToken cancellationToken = default)
    {
        foreach (var (key, value) in dto.Settings)
        {
            var existing = await unitOfWork.Repository<SiteSetting>().Query()
                .FirstOrDefaultAsync(s => s.Key == key, cancellationToken);
            if (existing is null)
            {
                await unitOfWork.Repository<SiteSetting>().AddAsync(new SiteSetting { Key = key, Value = value }, cancellationToken);
            }
            else
            {
                existing.Value = value;
                unitOfWork.Repository<SiteSetting>().Update(existing);
            }
        }
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<PagedResult<ContactMessageDto>> GetContactMessagesAsync(PaginationParams pagination, CancellationToken cancellationToken = default)
    {
        var query = unitOfWork.Repository<ContactMessage>().Query();
        query = ApplySort(query, pagination, c => c.CreatedDate, descending: true);
        return await ToPagedAsync(query, pagination, mapper.Map<List<ContactMessageDto>>, cancellationToken);
    }

    public async Task MarkContactReadAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var msg = await unitOfWork.Repository<ContactMessage>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Message not found.");
        msg.IsRead = true;
        unitOfWork.Repository<ContactMessage>().Update(msg);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static List<MenuItemDto> MapMenuItems(List<CmsPage> pages, MenuGroup group)
        => pages.Where(p => p.MenuGroup == group)
            .Select(p => new MenuItemDto
            {
                Label = p.Title,
                Route = $"/{p.Slug}",
                DisplayOrder = p.DisplayOrder
            }).ToList();

    private async Task EnsureUniqueSlugAsync(string slug, Guid? excludeId, CancellationToken cancellationToken)
    {
        var normalized = slug.Trim().ToLowerInvariant();
        var exists = await unitOfWork.Repository<CmsPage>().Query()
            .AnyAsync(p => p.Slug == normalized && p.Id != excludeId, cancellationToken);
        if (exists)
            throw new AppException($"Slug '{normalized}' already exists.", 400);
    }

    private static IQueryable<T> ApplySort<T>(IQueryable<T> query, PaginationParams pagination, System.Linq.Expressions.Expression<Func<T, object>> defaultKey, bool descending = false)
    {
        if (string.IsNullOrWhiteSpace(pagination.SortBy))
            return descending ? query.OrderByDescending(defaultKey) : query.OrderBy(defaultKey);

        return descending ? query.OrderByDescending(defaultKey) : query.OrderBy(defaultKey);
    }

    private static async Task<PagedResult<TDto>> ToPagedAsync<TEntity, TDto>(
        IQueryable<TEntity> query,
        PaginationParams pagination,
        Func<List<TEntity>, List<TDto>> map,
        CancellationToken cancellationToken)
    {
        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<TDto>
        {
            Items = map(items),
            PageNumber = pagination.PageNumber,
            PageSize = pagination.PageSize,
            TotalCount = total
        };
    }
}
