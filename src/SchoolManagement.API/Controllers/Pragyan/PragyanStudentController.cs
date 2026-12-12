using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Business.DTOs.Common;
using SchoolManagement.Business.DTOs.Pragyan;
using SchoolManagement.Business.Interfaces;
using SchoolManagement.Domain.Enums;

namespace SchoolManagement.API.Controllers.Pragyan;

/// <summary>Pragyan student records, managed by a Pragyan admin.</summary>
[ApiController]
[Route("api/pragyan/students")]
[Authorize(AuthenticationSchemes = AppRoles.PragyanScheme, Roles = AppRoles.PragyanAdmin)]
public class PragyanStudentController(IPragyanStudentService studentService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PragyanPagedResult<PragyanStudentDto>>>> GetAll(
        [FromQuery] PragyanStudentQuery query, CancellationToken ct)
        => Ok(ApiResponse<PragyanPagedResult<PragyanStudentDto>>.Ok(await studentService.GetStudentsAsync(query, ct)));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<PragyanStudentDto>>> Get(Guid id, CancellationToken ct)
        => Ok(ApiResponse<PragyanStudentDto>.Ok(await studentService.GetStudentAsync(id, ct)));

    [HttpPost]
    public async Task<ActionResult<ApiResponse<PragyanStudentDto>>> Create(
        [FromBody] PragyanStudentUpsertDto dto, CancellationToken ct)
        => Ok(ApiResponse<PragyanStudentDto>.Ok(await studentService.CreateStudentAsync(dto, ct), "Student added."));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<PragyanStudentDto>>> Update(
        Guid id, [FromBody] PragyanStudentUpsertDto dto, CancellationToken ct)
        => Ok(ApiResponse<PragyanStudentDto>.Ok(await studentService.UpdateStudentAsync(id, dto, ct), "Student updated."));

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse>> Delete(Guid id, CancellationToken ct)
    {
        await studentService.DeleteStudentAsync(id, ct);
        return Ok(ApiResponse.Ok("Student deleted."));
    }

    /// <summary>Mark a student's enrollment as verified / not verified.</summary>
    [HttpPatch("{id:guid}/enrollment-verification")]
    public async Task<ActionResult<ApiResponse<PragyanStudentDto>>> SetEnrollmentVerified(
        Guid id, [FromQuery] bool verified, CancellationToken ct)
        => Ok(ApiResponse<PragyanStudentDto>.Ok(
            await studentService.SetEnrollmentVerifiedAsync(id, verified, ct),
            verified ? "Enrollment verified." : "Enrollment marked as not verified."));

    // ---------- Public: Enrollment Verification page ----------

    /// <summary>Verify an enrollment by Enrollment No. + Date of Birth + captcha (captcha from result/captcha).</summary>
    [HttpPost("verify-enrollment")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<PragyanEnrollmentVerificationDto>>> VerifyEnrollment(
        [FromBody] PragyanEnrollmentVerifyRequestDto request, CancellationToken ct)
        => Ok(ApiResponse<PragyanEnrollmentVerificationDto>.Ok(await studentService.VerifyEnrollmentAsync(request, ct)));

    // ---------- Public: Examination Result page ----------

    /// <summary>New captcha for the public result lookup.</summary>
    [HttpGet("result/captcha")]
    [AllowAnonymous]
    public ActionResult<ApiResponse<PragyanCaptchaDto>> ResultCaptcha()
        => Ok(ApiResponse<PragyanCaptchaDto>.Ok(studentService.CreateResultCaptcha()));

    /// <summary>Student result by Enrollment No. + Roll No. + Date of Birth + captcha.</summary>
    [HttpPost("result")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<PragyanResultDto>>> Result(
        [FromBody] PragyanResultRequestDto request, CancellationToken ct)
        => Ok(ApiResponse<PragyanResultDto>.Ok(await studentService.GetResultAsync(request, ct)));
}
