using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Business.DTOs.Auth;
using SchoolManagement.Business.DTOs.Cms;
using SchoolManagement.Business.DTOs.Common;
using SchoolManagement.Business.DTOs.SchoolAdmin;
using SchoolManagement.Business.Interfaces;
using SchoolManagement.Domain.Enums;
using SchoolManagement.Domain.Exceptions;

namespace SchoolManagement.API.Controllers;

[ApiController]
[Route("api/public")]
[AllowAnonymous]
public class PublicWebsiteController(
    ICmsService cmsService,
    ISchoolAdminService schoolAdminService,
    ICaptchaService captchaService) : ControllerBase
{
    [HttpGet("home")]
    public async Task<ActionResult<ApiResponse<PublicHomeDto>>> GetHome(CancellationToken cancellationToken)
    {
        var data = await cmsService.GetHomeAsync(cancellationToken);
        return Ok(ApiResponse<PublicHomeDto>.Ok(data));
    }

    [HttpGet("menu")]
    public async Task<ActionResult<ApiResponse<PublicMenuDto>>> GetMenu(CancellationToken cancellationToken)
    {
        var data = await cmsService.GetMenuAsync(cancellationToken);
        return Ok(ApiResponse<PublicMenuDto>.Ok(data));
    }

    [HttpGet("pages/{*slug}")]
    public async Task<ActionResult<ApiResponse<CmsPageDto>>> GetPage(string slug, CancellationToken cancellationToken)
    {
        var page = await cmsService.GetPublishedPageBySlugAsync(slug, cancellationToken);
        if (page is null)
            return NotFound(ApiResponse<CmsPageDto>.Fail("Page not found."));
        return Ok(ApiResponse<CmsPageDto>.Ok(page));
    }

    [HttpGet("news")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<CmsNewsDto>>>> GetNews(
        [FromQuery] int count = 10, CancellationToken cancellationToken = default)
    {
        var data = await cmsService.GetPublishedNewsAsync(count, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<CmsNewsDto>>.Ok(data));
    }

    [HttpGet("notices")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<CmsNoticeDto>>>> GetNotices(
        [FromQuery] NoticeTypeFilter? type, [FromQuery] int count = 20, CancellationToken cancellationToken = default)
    {
        var data = await cmsService.GetPublishedNoticesAsync(type, count, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<CmsNoticeDto>>.Ok(data));
    }

    [HttpGet("downloads")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<CmsDownloadDto>>>> GetDownloads(
        [FromQuery] DownloadCategory? category, CancellationToken cancellationToken = default)
    {
        var data = await cmsService.GetPublishedDownloadsAsync(category, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<CmsDownloadDto>>.Ok(data));
    }

    [HttpGet("settings")]
    public async Task<ActionResult<ApiResponse<Dictionary<string, string>>>> GetSettings(CancellationToken cancellationToken)
    {
        var data = await cmsService.GetPublicSettingsAsync(cancellationToken);
        return Ok(ApiResponse<Dictionary<string, string>>.Ok(data));
    }

    [HttpPost("contact")]
    public async Task<ActionResult<ApiResponse>> SubmitContact(
        [FromBody] SubmitContactDto dto, CancellationToken cancellationToken)
    {
        await cmsService.SubmitContactAsync(dto, cancellationToken);
        return Ok(ApiResponse.Ok("Thank you. Your message has been submitted."));
    }

    [HttpGet("sessions")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<PublicSessionDto>>>> GetSessions(CancellationToken cancellationToken)
        => Ok(ApiResponse<IReadOnlyList<PublicSessionDto>>.Ok(await schoolAdminService.GetPublicSessionsAsync(cancellationToken)));

    [HttpGet("schools")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<PublicSchoolDto>>>> GetSchools(CancellationToken cancellationToken)
        => Ok(ApiResponse<IReadOnlyList<PublicSchoolDto>>.Ok(await schoolAdminService.GetPublicSchoolsAsync(cancellationToken)));

    [HttpGet("admit-card")]
    public async Task<ActionResult<ApiResponse<PublicAdmitCardDto>>> LookupAdmitCard(
        [FromQuery] string enrollmentNo, [FromQuery] Guid? sessionId, [FromQuery] Guid? schoolId, CancellationToken cancellationToken)
    {
        var data = await schoolAdminService.LookupAdmitCardAsync(enrollmentNo, sessionId, schoolId, cancellationToken);
        if (data is null)
            return NotFound(ApiResponse<PublicAdmitCardDto>.Fail("Admit card not found."));
        return Ok(ApiResponse<PublicAdmitCardDto>.Ok(data));
    }

    [HttpPost("admit-card")]
    public async Task<ActionResult<ApiResponse<PublicAdmitCardDto>>> LookupAdmitCardWithCaptcha(
        [FromBody] PublicLookupRequestDto request, CancellationToken cancellationToken)
    {
        EnsureCaptcha(request.CaptchaId, request.CaptchaAnswer);
        var sessionId = request.SessionId == Guid.Empty ? (Guid?)null : request.SessionId;
        var data = await schoolAdminService.LookupAdmitCardAsync(
            request.EnrollmentNo, sessionId, request.SchoolId, cancellationToken);
        if (data is null)
            return NotFound(ApiResponse<PublicAdmitCardDto>.Fail("Admit card not found."));
        return Ok(ApiResponse<PublicAdmitCardDto>.Ok(data));
    }

    [HttpGet("result")]
    public async Task<ActionResult<ApiResponse<PublicExamResultDto>>> LookupResult(
        [FromQuery] string enrollmentNo, [FromQuery] Guid? sessionId, [FromQuery] Guid? schoolId, CancellationToken cancellationToken)
    {
        var data = await schoolAdminService.LookupExamResultAsync(enrollmentNo, sessionId, schoolId, cancellationToken);
        if (data is null)
            return NotFound(ApiResponse<PublicExamResultDto>.Fail("Result not found."));
        return Ok(ApiResponse<PublicExamResultDto>.Ok(data));
    }

    [HttpPost("result")]
    public async Task<ActionResult<ApiResponse<PublicExamResultDto>>> LookupResultWithCaptcha(
        [FromBody] PublicLookupRequestDto request, CancellationToken cancellationToken)
    {
        EnsureCaptcha(request.CaptchaId, request.CaptchaAnswer);
        var sessionId = request.SessionId == Guid.Empty ? (Guid?)null : request.SessionId;
        var data = await schoolAdminService.LookupExamResultAsync(
            request.EnrollmentNo, sessionId, request.SchoolId, cancellationToken);
        if (data is null)
            return NotFound(ApiResponse<PublicExamResultDto>.Fail("Result not found."));
        return Ok(ApiResponse<PublicExamResultDto>.Ok(data));
    }

    private void EnsureCaptcha(string captchaId, string captchaAnswer)
    {
        if (!captchaService.Validate(captchaId, captchaAnswer))
            throw new BadRequestException("Invalid or expired captcha. Please try again.");
    }

    [HttpGet("courses")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<PublicCourseOfferingDto>>>> GetCourses(
        [FromQuery] Guid? schoolId, CancellationToken cancellationToken)
        => Ok(ApiResponse<IReadOnlyList<PublicCourseOfferingDto>>.Ok(
            await schoolAdminService.GetPublicCourseOfferingsAsync(schoolId, cancellationToken)));
}
