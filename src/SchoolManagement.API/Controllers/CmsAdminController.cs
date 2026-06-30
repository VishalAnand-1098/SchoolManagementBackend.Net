using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Business.DTOs.Cms;
using SchoolManagement.Business.DTOs.Common;
using SchoolManagement.Business.Interfaces;

namespace SchoolManagement.API.Controllers;

[ApiController]
[Route("api/cms")]
[Authorize(Roles = "SuperAdmin")]
public class CmsAdminController(ICmsService cmsService) : ControllerBase
{
    // Pages
    [HttpGet("pages")]
    public async Task<ActionResult<ApiResponse<PagedResult<CmsPageDto>>>> GetPages(
        [FromQuery] PaginationParams pagination, CancellationToken cancellationToken)
        => Ok(ApiResponse<PagedResult<CmsPageDto>>.Ok(await cmsService.GetPagesAsync(pagination, cancellationToken)));

    [HttpGet("pages/{id:guid}")]
    public async Task<ActionResult<ApiResponse<CmsPageDto>>> GetPage(Guid id, CancellationToken cancellationToken)
        => Ok(ApiResponse<CmsPageDto>.Ok(await cmsService.GetPageByIdAsync(id, cancellationToken)));

    [HttpPost("pages")]
    public async Task<ActionResult<ApiResponse<CmsPageDto>>> CreatePage(
        [FromBody] CreateUpdateCmsPageDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<CmsPageDto>.Ok(await cmsService.CreatePageAsync(dto, cancellationToken), "Page created."));

    [HttpPut("pages/{id:guid}")]
    public async Task<ActionResult<ApiResponse<CmsPageDto>>> UpdatePage(
        Guid id, [FromBody] CreateUpdateCmsPageDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<CmsPageDto>.Ok(await cmsService.UpdatePageAsync(id, dto, cancellationToken), "Page updated."));

    [HttpDelete("pages/{id:guid}")]
    public async Task<ActionResult<ApiResponse>> DeletePage(Guid id, CancellationToken cancellationToken)
    {
        await cmsService.DeletePageAsync(id, cancellationToken);
        return Ok(ApiResponse.Ok("Page deleted."));
    }

    [HttpPut("pages/reorder")]
    public async Task<ActionResult<ApiResponse>> ReorderPages(
        [FromBody] List<ReorderItemDto> items, CancellationToken cancellationToken)
    {
        await cmsService.ReorderPagesAsync(items, cancellationToken);
        return Ok(ApiResponse.Ok("Pages reordered."));
    }

    // Sliders
    [HttpGet("sliders")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<CmsSliderDto>>>> GetSliders(CancellationToken cancellationToken)
        => Ok(ApiResponse<IReadOnlyList<CmsSliderDto>>.Ok(await cmsService.GetSlidersAsync(cancellationToken)));

    [HttpPost("sliders")]
    public async Task<ActionResult<ApiResponse<CmsSliderDto>>> CreateSlider(
        [FromBody] CreateUpdateCmsSliderDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<CmsSliderDto>.Ok(await cmsService.CreateSliderAsync(dto, cancellationToken), "Slider created."));

    [HttpPut("sliders/{id:guid}")]
    public async Task<ActionResult<ApiResponse<CmsSliderDto>>> UpdateSlider(
        Guid id, [FromBody] CreateUpdateCmsSliderDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<CmsSliderDto>.Ok(await cmsService.UpdateSliderAsync(id, dto, cancellationToken), "Slider updated."));

    [HttpDelete("sliders/{id:guid}")]
    public async Task<ActionResult<ApiResponse>> DeleteSlider(Guid id, CancellationToken cancellationToken)
    {
        await cmsService.DeleteSliderAsync(id, cancellationToken);
        return Ok(ApiResponse.Ok("Slider deleted."));
    }

    // News
    [HttpGet("news")]
    public async Task<ActionResult<ApiResponse<PagedResult<CmsNewsDto>>>> GetNews(
        [FromQuery] PaginationParams pagination, CancellationToken cancellationToken)
        => Ok(ApiResponse<PagedResult<CmsNewsDto>>.Ok(await cmsService.GetNewsAdminAsync(pagination, cancellationToken)));

    [HttpPost("news")]
    public async Task<ActionResult<ApiResponse<CmsNewsDto>>> CreateNews(
        [FromBody] CreateUpdateCmsNewsDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<CmsNewsDto>.Ok(await cmsService.CreateNewsAsync(dto, cancellationToken), "News created."));

    [HttpPut("news/{id:guid}")]
    public async Task<ActionResult<ApiResponse<CmsNewsDto>>> UpdateNews(
        Guid id, [FromBody] CreateUpdateCmsNewsDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<CmsNewsDto>.Ok(await cmsService.UpdateNewsAsync(id, dto, cancellationToken), "News updated."));

    [HttpDelete("news/{id:guid}")]
    public async Task<ActionResult<ApiResponse>> DeleteNews(Guid id, CancellationToken cancellationToken)
    {
        await cmsService.DeleteNewsAsync(id, cancellationToken);
        return Ok(ApiResponse.Ok("News deleted."));
    }

    // Notices
    [HttpGet("notices")]
    public async Task<ActionResult<ApiResponse<PagedResult<CmsNoticeDto>>>> GetNotices(
        [FromQuery] PaginationParams pagination, CancellationToken cancellationToken)
        => Ok(ApiResponse<PagedResult<CmsNoticeDto>>.Ok(await cmsService.GetNoticesAdminAsync(pagination, cancellationToken)));

    [HttpPost("notices")]
    public async Task<ActionResult<ApiResponse<CmsNoticeDto>>> CreateNotice(
        [FromBody] CreateUpdateCmsNoticeDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<CmsNoticeDto>.Ok(await cmsService.CreateNoticeAsync(dto, cancellationToken), "Notice created."));

    [HttpPut("notices/{id:guid}")]
    public async Task<ActionResult<ApiResponse<CmsNoticeDto>>> UpdateNotice(
        Guid id, [FromBody] CreateUpdateCmsNoticeDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<CmsNoticeDto>.Ok(await cmsService.UpdateNoticeAsync(id, dto, cancellationToken), "Notice updated."));

    [HttpDelete("notices/{id:guid}")]
    public async Task<ActionResult<ApiResponse>> DeleteNotice(Guid id, CancellationToken cancellationToken)
    {
        await cmsService.DeleteNoticeAsync(id, cancellationToken);
        return Ok(ApiResponse.Ok("Notice deleted."));
    }

    // Downloads
    [HttpGet("downloads")]
    public async Task<ActionResult<ApiResponse<PagedResult<CmsDownloadDto>>>> GetDownloads(
        [FromQuery] PaginationParams pagination, CancellationToken cancellationToken)
        => Ok(ApiResponse<PagedResult<CmsDownloadDto>>.Ok(await cmsService.GetDownloadsAdminAsync(pagination, cancellationToken)));

    [HttpPost("downloads")]
    public async Task<ActionResult<ApiResponse<CmsDownloadDto>>> CreateDownload(
        [FromBody] CreateUpdateCmsDownloadDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<CmsDownloadDto>.Ok(await cmsService.CreateDownloadAsync(dto, cancellationToken), "Download created."));

    [HttpPut("downloads/{id:guid}")]
    public async Task<ActionResult<ApiResponse<CmsDownloadDto>>> UpdateDownload(
        Guid id, [FromBody] CreateUpdateCmsDownloadDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<CmsDownloadDto>.Ok(await cmsService.UpdateDownloadAsync(id, dto, cancellationToken), "Download updated."));

    [HttpDelete("downloads/{id:guid}")]
    public async Task<ActionResult<ApiResponse>> DeleteDownload(Guid id, CancellationToken cancellationToken)
    {
        await cmsService.DeleteDownloadAsync(id, cancellationToken);
        return Ok(ApiResponse.Ok("Download deleted."));
    }

    // Settings
    [HttpGet("settings")]
    public async Task<ActionResult<ApiResponse<Dictionary<string, string>>>> GetSettings(CancellationToken cancellationToken)
        => Ok(ApiResponse<Dictionary<string, string>>.Ok(await cmsService.GetSettingsAsync(cancellationToken)));

    [HttpPut("settings")]
    public async Task<ActionResult<ApiResponse>> UpdateSettings(
        [FromBody] UpdateSiteSettingsDto dto, CancellationToken cancellationToken)
    {
        await cmsService.UpdateSettingsAsync(dto, cancellationToken);
        return Ok(ApiResponse.Ok("Settings updated."));
    }

    // Contact messages
    [HttpGet("contact-messages")]
    public async Task<ActionResult<ApiResponse<PagedResult<ContactMessageDto>>>> GetContactMessages(
        [FromQuery] PaginationParams pagination, CancellationToken cancellationToken)
        => Ok(ApiResponse<PagedResult<ContactMessageDto>>.Ok(await cmsService.GetContactMessagesAsync(pagination, cancellationToken)));

    [HttpPut("contact-messages/{id:guid}/read")]
    public async Task<ActionResult<ApiResponse>> MarkContactRead(Guid id, CancellationToken cancellationToken)
    {
        await cmsService.MarkContactReadAsync(id, cancellationToken);
        return Ok(ApiResponse.Ok("Marked as read."));
    }
}
