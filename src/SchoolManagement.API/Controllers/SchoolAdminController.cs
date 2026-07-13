using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolManagement.Business.DTOs.Common;
using SchoolManagement.Business.DTOs.SchoolAdmin;
using SchoolManagement.Business.Interfaces;

namespace SchoolManagement.API.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "SuperAdmin")]
public class SchoolAdminController(ISchoolAdminService schoolAdminService) : ControllerBase
{
    [HttpGet("dashboard/stats")]
    public async Task<ActionResult<ApiResponse<DashboardStatsDto>>> GetStats(CancellationToken cancellationToken)
        => Ok(ApiResponse<DashboardStatsDto>.Ok(await schoolAdminService.GetDashboardStatsAsync(cancellationToken)));

    // Schools
    [HttpGet("schools")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<SchoolDto>>>> GetSchools(CancellationToken cancellationToken)
        => Ok(ApiResponse<IReadOnlyList<SchoolDto>>.Ok(await schoolAdminService.GetSchoolsAsync(cancellationToken)));

    [HttpGet("schools/{id:guid}")]
    public async Task<ActionResult<ApiResponse<SchoolDto>>> GetSchool(Guid id, CancellationToken cancellationToken)
        => Ok(ApiResponse<SchoolDto>.Ok(await schoolAdminService.GetSchoolByIdAsync(id, cancellationToken)));

    [HttpPost("schools")]
    public async Task<ActionResult<ApiResponse<SchoolDto>>> CreateSchool(
        [FromBody] CreateUpdateSchoolDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<SchoolDto>.Ok(await schoolAdminService.CreateSchoolAsync(dto, cancellationToken), "School created."));

    [HttpPut("schools/{id:guid}")]
    public async Task<ActionResult<ApiResponse<SchoolDto>>> UpdateSchool(
        Guid id, [FromBody] CreateUpdateSchoolDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<SchoolDto>.Ok(await schoolAdminService.UpdateSchoolAsync(id, dto, cancellationToken), "School updated."));

    [HttpDelete("schools/{id:guid}")]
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
    public async Task<ActionResult<ApiResponse<AcademicSessionDto>>> CreateSession(
        [FromBody] CreateUpdateSessionDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<AcademicSessionDto>.Ok(await schoolAdminService.CreateSessionAsync(dto, cancellationToken), "Session created."));

    [HttpPut("sessions/{id:guid}")]
    public async Task<ActionResult<ApiResponse<AcademicSessionDto>>> UpdateSession(
        Guid id, [FromBody] CreateUpdateSessionDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<AcademicSessionDto>.Ok(await schoolAdminService.UpdateSessionAsync(id, dto, cancellationToken), "Session updated."));

    [HttpPut("sessions/{id:guid}/set-current")]
    public async Task<ActionResult<ApiResponse>> SetCurrentSession(Guid id, CancellationToken cancellationToken)
    {
        await schoolAdminService.SetCurrentSessionAsync(id, cancellationToken);
        return Ok(ApiResponse.Ok("Current session updated."));
    }

    [HttpDelete("sessions/{id:guid}")]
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
    public async Task<ActionResult<ApiResponse<AcademicClassDto>>> CreateClass(
        [FromBody] CreateUpdateClassDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<AcademicClassDto>.Ok(await schoolAdminService.CreateClassAsync(dto, cancellationToken), "Class created."));

    [HttpPut("classes/{id:guid}")]
    public async Task<ActionResult<ApiResponse<AcademicClassDto>>> UpdateClass(
        Guid id, [FromBody] CreateUpdateClassDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<AcademicClassDto>.Ok(await schoolAdminService.UpdateClassAsync(id, dto, cancellationToken), "Class updated."));

    [HttpDelete("classes/{id:guid}")]
    public async Task<ActionResult<ApiResponse>> DeleteClass(Guid id, CancellationToken cancellationToken)
    {
        await schoolAdminService.DeleteClassAsync(id, cancellationToken);
        return Ok(ApiResponse.Ok("Class deleted."));
    }

    // Subjects
    [HttpGet("subjects")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<SubjectDto>>>> GetSubjects(
        [FromQuery] Guid? classId, CancellationToken cancellationToken)
        => Ok(ApiResponse<IReadOnlyList<SubjectDto>>.Ok(await schoolAdminService.GetSubjectsAsync(classId, cancellationToken)));

    [HttpPost("subjects")]
    public async Task<ActionResult<ApiResponse<SubjectDto>>> CreateSubject(
        [FromBody] CreateUpdateSubjectDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<SubjectDto>.Ok(await schoolAdminService.CreateSubjectAsync(dto, cancellationToken), "Subject created."));

    [HttpPut("subjects/{id:guid}")]
    public async Task<ActionResult<ApiResponse<SubjectDto>>> UpdateSubject(
        Guid id, [FromBody] CreateUpdateSubjectDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<SubjectDto>.Ok(await schoolAdminService.UpdateSubjectAsync(id, dto, cancellationToken), "Subject updated."));

    [HttpDelete("subjects/{id:guid}")]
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
        => Ok(ApiResponse<PagedResult<StudentDto>>.Ok(await schoolAdminService.GetStudentsAsync(pagination, filter, cancellationToken)));

    [HttpGet("students/{id:guid}")]
    public async Task<ActionResult<ApiResponse<StudentDto>>> GetStudent(Guid id, CancellationToken cancellationToken)
        => Ok(ApiResponse<StudentDto>.Ok(await schoolAdminService.GetStudentByIdAsync(id, cancellationToken)));

    [HttpPost("students")]
    public async Task<ActionResult<ApiResponse<StudentDto>>> CreateStudent(
        [FromBody] CreateUpdateStudentDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<StudentDto>.Ok(await schoolAdminService.CreateStudentAsync(dto, cancellationToken), "Student added."));

    [HttpPut("students/{id:guid}")]
    public async Task<ActionResult<ApiResponse<StudentDto>>> UpdateStudent(
        Guid id, [FromBody] CreateUpdateStudentDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<StudentDto>.Ok(await schoolAdminService.UpdateStudentAsync(id, dto, cancellationToken), "Student updated."));

    [HttpDelete("students/{id:guid}")]
    public async Task<ActionResult<ApiResponse>> DeleteStudent(Guid id, CancellationToken cancellationToken)
    {
        await schoolAdminService.DeleteStudentAsync(id, cancellationToken);
        return Ok(ApiResponse.Ok("Student deleted."));
    }

    // Admit cards
    [HttpGet("admit-cards")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<AdmitCardDto>>>> GetAdmitCards(
        [FromQuery] StudentFilterParams filter, CancellationToken cancellationToken)
        => Ok(ApiResponse<IReadOnlyList<AdmitCardDto>>.Ok(await schoolAdminService.GetAdmitCardsAsync(filter, cancellationToken)));

    [HttpPost("admit-cards")]
    public async Task<ActionResult<ApiResponse<AdmitCardDto>>> UpsertAdmitCard(
        [FromBody] CreateUpdateAdmitCardDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<AdmitCardDto>.Ok(await schoolAdminService.UpsertAdmitCardAsync(dto, cancellationToken), "Admit card saved."));

    [HttpPut("admit-cards/{studentId:guid}/publish")]
    public async Task<ActionResult<ApiResponse>> PublishAdmitCard(Guid studentId, CancellationToken cancellationToken)
    {
        await schoolAdminService.PublishAdmitCardAsync(studentId, cancellationToken);
        return Ok(ApiResponse.Ok("Admit card published to website."));
    }

    [HttpPut("admit-cards/{studentId:guid}/unpublish")]
    public async Task<ActionResult<ApiResponse>> UnpublishAdmitCard(Guid studentId, CancellationToken cancellationToken)
    {
        await schoolAdminService.UnpublishAdmitCardAsync(studentId, cancellationToken);
        return Ok(ApiResponse.Ok("Admit card unpublished."));
    }

    // Results
    [HttpGet("results")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ExamResultDto>>>> GetResults(
        [FromQuery] StudentFilterParams filter, CancellationToken cancellationToken)
        => Ok(ApiResponse<IReadOnlyList<ExamResultDto>>.Ok(await schoolAdminService.GetExamResultsAsync(filter, cancellationToken)));

    [HttpPost("results")]
    public async Task<ActionResult<ApiResponse<ExamResultDto>>> UpsertResult(
        [FromBody] CreateUpdateExamResultDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<ExamResultDto>.Ok(await schoolAdminService.UpsertExamResultAsync(dto, cancellationToken), "Result saved."));

    [HttpPut("results/{studentId:guid}/publish")]
    public async Task<ActionResult<ApiResponse>> PublishResult(Guid studentId, CancellationToken cancellationToken)
    {
        await schoolAdminService.PublishExamResultAsync(studentId, cancellationToken);
        return Ok(ApiResponse.Ok("Result published to website."));
    }

    [HttpPut("results/{studentId:guid}/unpublish")]
    public async Task<ActionResult<ApiResponse>> UnpublishResult(Guid studentId, CancellationToken cancellationToken)
    {
        await schoolAdminService.UnpublishExamResultAsync(studentId, cancellationToken);
        return Ok(ApiResponse.Ok("Result unpublished."));
    }

    // Courses
    [HttpGet("courses")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<CourseOfferingDto>>>> GetCourses(
        [FromQuery] Guid? schoolId, CancellationToken cancellationToken)
        => Ok(ApiResponse<IReadOnlyList<CourseOfferingDto>>.Ok(await schoolAdminService.GetCourseOfferingsAsync(schoolId, cancellationToken)));

    [HttpPost("courses")]
    public async Task<ActionResult<ApiResponse<CourseOfferingDto>>> CreateCourse(
        [FromBody] CreateUpdateCourseOfferingDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<CourseOfferingDto>.Ok(await schoolAdminService.CreateCourseOfferingAsync(dto, cancellationToken), "Course created."));

    [HttpPut("courses/{id:guid}")]
    public async Task<ActionResult<ApiResponse<CourseOfferingDto>>> UpdateCourse(
        Guid id, [FromBody] CreateUpdateCourseOfferingDto dto, CancellationToken cancellationToken)
        => Ok(ApiResponse<CourseOfferingDto>.Ok(await schoolAdminService.UpdateCourseOfferingAsync(id, dto, cancellationToken), "Course updated."));

    [HttpDelete("courses/{id:guid}")]
    public async Task<ActionResult<ApiResponse>> DeleteCourse(Guid id, CancellationToken cancellationToken)
    {
        await schoolAdminService.DeleteCourseOfferingAsync(id, cancellationToken);
        return Ok(ApiResponse.Ok("Course deleted."));
    }
}
