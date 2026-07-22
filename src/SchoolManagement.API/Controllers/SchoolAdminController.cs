using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Business.DTOs.Common;
using SchoolManagement.Business.DTOs.SchoolAdmin;
using SchoolManagement.Business.Interfaces;
using SchoolManagement.Domain.Enums;
using SchoolManagement.Domain.Exceptions;

namespace SchoolManagement.API.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = $"{AppRoles.SuperAdmin},{AppRoles.SchoolAdmin}")]
public class SchoolAdminController(ISchoolAdminService schoolAdminService) : ControllerBase
{
    [HttpGet("dashboard/stats")]
    public async Task<ActionResult<ApiResponse<DashboardStatsDto>>> GetStats(CancellationToken cancellationToken)
    {
        var schoolId = GetScopedSchoolId();
        return Ok(ApiResponse<DashboardStatsDto>.Ok(
            await schoolAdminService.GetDashboardStatsAsync(schoolId, cancellationToken)));
    }

    // Schools
    [HttpGet("schools")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<SchoolDto>>>> GetSchools(CancellationToken cancellationToken)
    {
        var schools = await schoolAdminService.GetSchoolsAsync(cancellationToken);
        var schoolId = GetScopedSchoolId();
        if (schoolId.HasValue)
            schools = schools.Where(s => s.Id == schoolId.Value).ToList();
        return Ok(ApiResponse<IReadOnlyList<SchoolDto>>.Ok(schools));
    }

    [HttpGet("schools/{id:guid}")]
    [Authorize(Roles = AppRoles.SuperAdmin)]
    public async Task<ActionResult<ApiResponse<SchoolDto>>> GetSchool(Guid id, CancellationToken cancellationToken)
        => Ok(ApiResponse<SchoolDto>.Ok(await schoolAdminService.GetSchoolByIdAsync(id, cancellationToken)));

    [HttpPost("schools")]
    [Authorize(Roles = AppRoles.SuperAdmin)]
    public async Task<ActionResult<ApiResponse<SchoolDto>>> CreateSchool(
        [FromBody] CreateUpdateSchoolDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<SchoolDto>.Ok(await schoolAdminService.CreateSchoolAsync(dto, cancellationToken), "School created."));

    [HttpPut("schools/{id:guid}")]
    [Authorize(Roles = AppRoles.SuperAdmin)]
    public async Task<ActionResult<ApiResponse<SchoolDto>>> UpdateSchool(
        Guid id, [FromBody] CreateUpdateSchoolDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<SchoolDto>.Ok(await schoolAdminService.UpdateSchoolAsync(id, dto, cancellationToken), "School updated."));

    [HttpDelete("schools/{id:guid}")]
    [Authorize(Roles = AppRoles.SuperAdmin)]
    public async Task<ActionResult<ApiResponse>> DeleteSchool(Guid id, CancellationToken cancellationToken)
    {
        await schoolAdminService.DeleteSchoolAsync(id, cancellationToken);
        return Ok(ApiResponse.Ok("School deleted."));
    }

    // Sessions
    [HttpGet("sessions")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<AcademicSessionDto>>>> GetSessions(CancellationToken cancellationToken)
        => Ok(ApiResponse<IReadOnlyList<AcademicSessionDto>>.Ok(await schoolAdminService.GetSessionsAsync(cancellationToken)));

    [HttpPost("sessions")]
    [Authorize(Roles = AppRoles.SuperAdmin)]
    public async Task<ActionResult<ApiResponse<AcademicSessionDto>>> CreateSession(
        [FromBody] CreateUpdateSessionDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<AcademicSessionDto>.Ok(await schoolAdminService.CreateSessionAsync(dto, cancellationToken), "Session created."));

    [HttpPut("sessions/{id:guid}")]
    [Authorize(Roles = AppRoles.SuperAdmin)]
    public async Task<ActionResult<ApiResponse<AcademicSessionDto>>> UpdateSession(
        Guid id, [FromBody] CreateUpdateSessionDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<AcademicSessionDto>.Ok(await schoolAdminService.UpdateSessionAsync(id, dto, cancellationToken), "Session updated."));

    [HttpDelete("sessions/{id:guid}")]
    [Authorize(Roles = AppRoles.SuperAdmin)]
    public async Task<ActionResult<ApiResponse>> DeleteSession(Guid id, CancellationToken cancellationToken)
    {
        await schoolAdminService.DeleteSessionAsync(id, cancellationToken);
        return Ok(ApiResponse.Ok("Session deleted."));
    }

    // Classes
    [HttpGet("classes")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<AcademicClassDto>>>> GetClasses(CancellationToken cancellationToken)
        => Ok(ApiResponse<IReadOnlyList<AcademicClassDto>>.Ok(await schoolAdminService.GetClassesAsync(cancellationToken)));

    [HttpPost("classes")]
    [Authorize(Roles = AppRoles.SuperAdmin)]
    public async Task<ActionResult<ApiResponse<AcademicClassDto>>> CreateClass(
        [FromBody] CreateUpdateClassDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<AcademicClassDto>.Ok(await schoolAdminService.CreateClassAsync(dto, cancellationToken), "Class created."));

    [HttpPut("classes/{id:guid}")]
    [Authorize(Roles = AppRoles.SuperAdmin)]
    public async Task<ActionResult<ApiResponse<AcademicClassDto>>> UpdateClass(
        Guid id, [FromBody] CreateUpdateClassDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<AcademicClassDto>.Ok(await schoolAdminService.UpdateClassAsync(id, dto, cancellationToken), "Class updated."));

    [HttpDelete("classes/{id:guid}")]
    [Authorize(Roles = AppRoles.SuperAdmin)]
    public async Task<ActionResult<ApiResponse>> DeleteClass(Guid id, CancellationToken cancellationToken)
    {
        await schoolAdminService.DeleteClassAsync(id, cancellationToken);
        return Ok(ApiResponse.Ok("Class deleted."));
    }

    // Subjects
    [HttpGet("subjects")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<SubjectDto>>>> GetSubjects(CancellationToken cancellationToken)
        => Ok(ApiResponse<IReadOnlyList<SubjectDto>>.Ok(await schoolAdminService.GetSubjectsAsync(cancellationToken)));

    [HttpPost("subjects")]
    [Authorize(Roles = AppRoles.SuperAdmin)]
    public async Task<ActionResult<ApiResponse<SubjectDto>>> CreateSubject(
        [FromBody] CreateUpdateSubjectDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<SubjectDto>.Ok(await schoolAdminService.CreateSubjectAsync(dto, cancellationToken), "Subject created."));

    [HttpPut("subjects/{id:guid}")]
    [Authorize(Roles = AppRoles.SuperAdmin)]
    public async Task<ActionResult<ApiResponse<SubjectDto>>> UpdateSubject(
        Guid id, [FromBody] CreateUpdateSubjectDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<SubjectDto>.Ok(await schoolAdminService.UpdateSubjectAsync(id, dto, cancellationToken), "Subject updated."));

    [HttpDelete("subjects/{id:guid}")]
    [Authorize(Roles = AppRoles.SuperAdmin)]
    public async Task<ActionResult<ApiResponse>> DeleteSubject(Guid id, CancellationToken cancellationToken)
    {
        await schoolAdminService.DeleteSubjectAsync(id, cancellationToken);
        return Ok(ApiResponse.Ok("Subject deleted."));
    }

    // Students
    [HttpGet("students")]
    public async Task<ActionResult<ApiResponse<PagedResult<StudentDto>>>> GetStudents(
        [FromQuery] PaginationParams pagination,
        [FromQuery] StudentFilterParams filter,
        CancellationToken cancellationToken)
    {
        ApplySchoolScope(filter);
        return Ok(ApiResponse<PagedResult<StudentDto>>.Ok(
            await schoolAdminService.GetStudentsAsync(pagination, filter, cancellationToken)));
    }

    [HttpGet("students/{id:guid}")]
    public async Task<ActionResult<ApiResponse<StudentDto>>> GetStudent(Guid id, CancellationToken cancellationToken)
    {
        var student = await schoolAdminService.GetStudentByIdAsync(id, cancellationToken);
        EnsureStudentAccess(student.SchoolId);
        return Ok(ApiResponse<StudentDto>.Ok(student));
    }

    [HttpPost("students")]
    public async Task<ActionResult<ApiResponse<StudentDto>>> CreateStudent(
        [FromBody] CreateUpdateStudentDto dto, CancellationToken cancellationToken)
    {
        ApplySchoolScope(dto);
        return Ok(ApiResponse<StudentDto>.Ok(await schoolAdminService.CreateStudentAsync(dto, cancellationToken), "Student added."));
    }

    [HttpPut("students/{id:guid}")]
    public async Task<ActionResult<ApiResponse<StudentDto>>> UpdateStudent(
        Guid id, [FromBody] CreateUpdateStudentDto dto, CancellationToken cancellationToken)
    {
        var existing = await schoolAdminService.GetStudentByIdAsync(id, cancellationToken);
        EnsureStudentAccess(existing.SchoolId);
        ApplySchoolScope(dto);
        return Ok(ApiResponse<StudentDto>.Ok(await schoolAdminService.UpdateStudentAsync(id, dto, cancellationToken), "Student updated."));
    }

    [HttpDelete("students/{id:guid}")]
    public async Task<ActionResult<ApiResponse>> DeleteStudent(Guid id, CancellationToken cancellationToken)
    {
        var existing = await schoolAdminService.GetStudentByIdAsync(id, cancellationToken);
        EnsureStudentAccess(existing.SchoolId);
        await schoolAdminService.DeleteStudentAsync(id, cancellationToken);
        return Ok(ApiResponse.Ok("Student deleted."));
    }

    [HttpPost("students/{id:guid}/enroll")]
    [Authorize(Roles = AppRoles.SuperAdmin)]
    public async Task<ActionResult<ApiResponse<StudentDto>>> EnrollStudent(Guid id, CancellationToken cancellationToken)
    {
        var existing = await schoolAdminService.GetStudentByIdAsync(id, cancellationToken);
        EnsureStudentAccess(existing.SchoolId);
        return Ok(ApiResponse<StudentDto>.Ok(
            await schoolAdminService.EnrollStudentAsync(id, cancellationToken),
            "Student enrolled successfully."));
    }

    [HttpGet("students/{id:guid}/admit-card")]
    public async Task<ActionResult<ApiResponse<AdmitCardDto>>> GetStudentAdmitCard(Guid id, CancellationToken cancellationToken)
    {
        var existing = await schoolAdminService.GetStudentByIdAsync(id, cancellationToken);
        EnsureStudentAccess(existing.SchoolId);
        return Ok(ApiResponse<AdmitCardDto>.Ok(await schoolAdminService.GetStudentAdmitCardAsync(id, cancellationToken)));
    }

    // Admit cards
    [HttpGet("admit-cards")]
    [Authorize(Roles = AppRoles.SuperAdmin)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<AdmitCardDto>>>> GetAdmitCards(
        [FromQuery] StudentFilterParams filter, CancellationToken cancellationToken)
        => Ok(ApiResponse<IReadOnlyList<AdmitCardDto>>.Ok(await schoolAdminService.GetAdmitCardsAsync(filter, cancellationToken)));

    [HttpPost("admit-cards")]
    [Authorize(Roles = AppRoles.SuperAdmin)]
    public async Task<ActionResult<ApiResponse<AdmitCardDto>>> UpsertAdmitCard(
        [FromBody] CreateUpdateAdmitCardDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<AdmitCardDto>.Ok(await schoolAdminService.UpsertAdmitCardAsync(dto, cancellationToken), "Admit card saved."));

    [HttpPut("admit-cards/{studentId:guid}/publish")]
    [Authorize(Roles = AppRoles.SuperAdmin)]
    public async Task<ActionResult<ApiResponse>> PublishAdmitCard(Guid studentId, CancellationToken cancellationToken)
    {
        await schoolAdminService.PublishAdmitCardAsync(studentId, cancellationToken);
        return Ok(ApiResponse.Ok("Admit card published to website."));
    }

    [HttpPut("admit-cards/{studentId:guid}/unpublish")]
    [Authorize(Roles = AppRoles.SuperAdmin)]
    public async Task<ActionResult<ApiResponse>> UnpublishAdmitCard(Guid studentId, CancellationToken cancellationToken)
    {
        await schoolAdminService.UnpublishAdmitCardAsync(studentId, cancellationToken);
        return Ok(ApiResponse.Ok("Admit card unpublished."));
    }

    // Results
    [HttpGet("results")]
    [Authorize(Roles = AppRoles.SuperAdmin)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ExamResultDto>>>> GetResults(
        [FromQuery] StudentFilterParams filter, CancellationToken cancellationToken)
        => Ok(ApiResponse<IReadOnlyList<ExamResultDto>>.Ok(await schoolAdminService.GetExamResultsAsync(filter, cancellationToken)));

    [HttpGet("results/{studentId:guid}")]
    public async Task<ActionResult<ApiResponse<ExamResultDto>>> GetResultByStudent(
        Guid studentId, CancellationToken cancellationToken)
        => Ok(ApiResponse<ExamResultDto>.Ok(await schoolAdminService.GetExamResultByStudentIdAsync(studentId, cancellationToken)));

    [HttpPost("results")]
    [Authorize(Roles = AppRoles.SuperAdmin)]
    public async Task<ActionResult<ApiResponse<ExamResultDto>>> UpsertResult(
        [FromBody] CreateUpdateExamResultDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<ExamResultDto>.Ok(await schoolAdminService.UpsertExamResultAsync(dto, cancellationToken), "Result saved."));

    [HttpPut("results/{studentId:guid}/publish")]
    [Authorize(Roles = AppRoles.SuperAdmin)]
    public async Task<ActionResult<ApiResponse>> PublishResult(Guid studentId, CancellationToken cancellationToken)
    {
        await schoolAdminService.PublishExamResultAsync(studentId, cancellationToken);
        return Ok(ApiResponse.Ok("Result published to website."));
    }

    [HttpPut("results/{studentId:guid}/unpublish")]
    [Authorize(Roles = AppRoles.SuperAdmin)]
    public async Task<ActionResult<ApiResponse>> UnpublishResult(Guid studentId, CancellationToken cancellationToken)
    {
        await schoolAdminService.UnpublishExamResultAsync(studentId, cancellationToken);
        return Ok(ApiResponse.Ok("Result unpublished."));
    }

    // Courses
    [HttpGet("courses")]
    [Authorize(Roles = AppRoles.SuperAdmin)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<CourseOfferingDto>>>> GetCourses(
        [FromQuery] Guid? schoolId, CancellationToken cancellationToken)
        => Ok(ApiResponse<IReadOnlyList<CourseOfferingDto>>.Ok(await schoolAdminService.GetCourseOfferingsAsync(schoolId, cancellationToken)));

    [HttpPost("courses")]
    [Authorize(Roles = AppRoles.SuperAdmin)]
    public async Task<ActionResult<ApiResponse<CourseOfferingDto>>> CreateCourse(
        [FromBody] CreateUpdateCourseOfferingDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<CourseOfferingDto>.Ok(await schoolAdminService.CreateCourseOfferingAsync(dto, cancellationToken), "Course created."));

    [HttpPut("courses/{id:guid}")]
    [Authorize(Roles = AppRoles.SuperAdmin)]
    public async Task<ActionResult<ApiResponse<CourseOfferingDto>>> UpdateCourse(
        Guid id, [FromBody] CreateUpdateCourseOfferingDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<CourseOfferingDto>.Ok(await schoolAdminService.UpdateCourseOfferingAsync(id, dto, cancellationToken), "Course updated."));

    [HttpDelete("courses/{id:guid}")]
    [Authorize(Roles = AppRoles.SuperAdmin)]
    public async Task<ActionResult<ApiResponse>> DeleteCourse(Guid id, CancellationToken cancellationToken)
    {
        await schoolAdminService.DeleteCourseOfferingAsync(id, cancellationToken);
        return Ok(ApiResponse.Ok("Course deleted."));
    }

    private bool IsSchoolAdminOnly()
        => User.IsInRole(AppRoles.SchoolAdmin) && !User.IsInRole(AppRoles.SuperAdmin);

    private Guid? GetScopedSchoolId()
    {
        if (!IsSchoolAdminOnly())
            return null;

        var claim = User.FindFirstValue("schoolId");
        if (!Guid.TryParse(claim, out var schoolId))
            throw new ForbiddenException("School admin account is not linked to a school.");
        return schoolId;
    }

    private void ApplySchoolScope(StudentFilterParams filter)
    {
        var schoolId = GetScopedSchoolId();
        if (schoolId.HasValue)
            filter.SchoolId = schoolId;
    }

    private void ApplySchoolScope(CreateUpdateStudentDto dto)
    {
        var schoolId = GetScopedSchoolId();
        if (schoolId.HasValue)
            dto.SchoolId = schoolId.Value;
    }

    private void EnsureStudentAccess(Guid studentSchoolId)
    {
        var schoolId = GetScopedSchoolId();
        if (schoolId.HasValue && studentSchoolId != schoolId.Value)
            throw new ForbiddenException("You can only manage students for your own school.");
    }
}
