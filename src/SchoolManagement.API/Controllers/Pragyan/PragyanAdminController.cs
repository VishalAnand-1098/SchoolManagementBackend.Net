using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Business.DTOs.Common;
using SchoolManagement.Business.DTOs.Pragyan;
using SchoolManagement.Business.Interfaces;
using SchoolManagement.Domain.Enums;
using SchoolManagement.Domain.Exceptions;

namespace SchoolManagement.API.Controllers.Pragyan;

/// <summary>Pragyan website admin: login, profile, dashboard and contact enquiries.</summary>
[ApiController]
[Route("api/pragyan/admin")]
[Authorize(AuthenticationSchemes = AppRoles.PragyanScheme, Roles = AppRoles.PragyanAdmin)]
public class PragyanAdminController(
    IPragyanAdminService adminService,
    IPragyanContactService contactService) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<PragyanLoginResponseDto>>> Login(
        [FromBody] PragyanLoginRequestDto request, CancellationToken ct)
        => Ok(ApiResponse<PragyanLoginResponseDto>.Ok(await adminService.LoginAsync(request, ct), "Login successful."));

    [HttpGet("me")]
    public async Task<ActionResult<ApiResponse<PragyanAdminDto>>> Me(CancellationToken ct)
        => Ok(ApiResponse<PragyanAdminDto>.Ok(await adminService.GetProfileAsync(AdminId, ct)));

    [HttpPost("change-password")]
    public async Task<ActionResult<ApiResponse>> ChangePassword([FromBody] PragyanChangePasswordDto dto, CancellationToken ct)
    {
        await adminService.ChangePasswordAsync(AdminId, dto, ct);
        return Ok(ApiResponse.Ok("Password changed."));
    }

    [HttpGet("dashboard/stats")]
    public async Task<ActionResult<ApiResponse<PragyanDashboardStatsDto>>> Stats(CancellationToken ct)
        => Ok(ApiResponse<PragyanDashboardStatsDto>.Ok(await adminService.GetDashboardStatsAsync(ct)));

    // Contact enquiries submitted via PragyanContactUsController
    [HttpGet("enquiries")]
    public async Task<ActionResult<ApiResponse<PragyanPagedResult<PragyanContactMessageDto>>>> Enquiries(
        [FromQuery] bool? unreadOnly, [FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken ct = default)
        => Ok(ApiResponse<PragyanPagedResult<PragyanContactMessageDto>>.Ok(
            await contactService.GetMessagesAsync(unreadOnly, page, pageSize, ct)));

    [HttpPatch("enquiries/{id:guid}/read")]
    public async Task<ActionResult<ApiResponse>> MarkRead(Guid id, [FromQuery] bool isRead = true, CancellationToken ct = default)
    {
        await contactService.SetReadAsync(id, isRead, ct);
        return Ok(ApiResponse.Ok(isRead ? "Marked as read." : "Marked as unread."));
    }

    [HttpDelete("enquiries/{id:guid}")]
    public async Task<ActionResult<ApiResponse>> DeleteEnquiry(Guid id, CancellationToken ct)
    {
        await contactService.DeleteAsync(id, ct);
        return Ok(ApiResponse.Ok("Enquiry deleted."));
    }

    private Guid AdminId =>
        Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
            ? id
            : throw new UnauthorizedException("Invalid token.");
}
