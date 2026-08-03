using SchoolManagement.Business.DTOs.Common;
using SchoolManagement.Business.DTOs.SchoolAdmin;

namespace SchoolManagement.Business.Interfaces;

public interface ISchoolAdminService
{
    Task<DashboardStatsDto> GetDashboardStatsAsync(Guid? schoolId = null, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SchoolDto>> GetSchoolsAsync(CancellationToken cancellationToken = default);
    Task<SchoolDto> GetSchoolByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<SchoolDto> CreateSchoolAsync(CreateUpdateSchoolDto dto, CancellationToken cancellationToken = default);
    Task<SchoolDto> UpdateSchoolAsync(Guid id, CreateUpdateSchoolDto dto, CancellationToken cancellationToken = default);
    Task DeleteSchoolAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AcademicSessionDto>> GetSessionsAsync(CancellationToken cancellationToken = default);
    Task<AcademicSessionDto> CreateSessionAsync(CreateUpdateSessionDto dto, CancellationToken cancellationToken = default);
    Task<AcademicSessionDto> UpdateSessionAsync(Guid id, CreateUpdateSessionDto dto, CancellationToken cancellationToken = default);
    Task DeleteSessionAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AcademicClassDto>> GetClassesAsync(CancellationToken cancellationToken = default);
    Task<AcademicClassDto> CreateClassAsync(CreateUpdateClassDto dto, CancellationToken cancellationToken = default);
    Task<AcademicClassDto> UpdateClassAsync(Guid id, CreateUpdateClassDto dto, CancellationToken cancellationToken = default);
    Task DeleteClassAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SubjectDto>> GetSubjectsAsync(CancellationToken cancellationToken = default);
    Task<SubjectDto> CreateSubjectAsync(CreateUpdateSubjectDto dto, CancellationToken cancellationToken = default);
    Task<SubjectDto> UpdateSubjectAsync(Guid id, CreateUpdateSubjectDto dto, CancellationToken cancellationToken = default);
    Task DeleteSubjectAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PagedResult<StudentDto>> GetStudentsAsync(PaginationParams pagination, StudentFilterParams filter, CancellationToken cancellationToken = default);
    Task<StudentDto> GetStudentByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<StudentDto> CreateStudentAsync(CreateUpdateStudentDto dto, CancellationToken cancellationToken = default);
    Task<StudentDto> UpdateStudentAsync(Guid id, CreateUpdateStudentDto dto, CancellationToken cancellationToken = default);
    Task DeleteStudentAsync(Guid id, CancellationToken cancellationToken = default);
    Task<StudentDto> EnrollStudentAsync(Guid id, CancellationToken cancellationToken = default);
    Task<AdmitCardDto> GetStudentAdmitCardAsync(Guid studentId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AdmitCardDto>> GetAdmitCardsAsync(StudentFilterParams filter, CancellationToken cancellationToken = default);
    Task<AdmitCardDto> UpsertAdmitCardAsync(CreateUpdateAdmitCardDto dto, CancellationToken cancellationToken = default);
    Task PublishAdmitCardAsync(Guid studentId, CancellationToken cancellationToken = default);
    Task UnpublishAdmitCardAsync(Guid studentId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ExamResultDto>> GetExamResultsAsync(StudentFilterParams filter, CancellationToken cancellationToken = default);
    Task<ExamResultDto> GetExamResultByStudentIdAsync(Guid studentId, CancellationToken cancellationToken = default);
    Task<ExamResultDto> UpsertExamResultAsync(CreateUpdateExamResultDto dto, CancellationToken cancellationToken = default);
    Task PublishExamResultAsync(Guid studentId, CancellationToken cancellationToken = default);
    Task UnpublishExamResultAsync(Guid studentId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CourseOfferingDto>> GetCourseOfferingsAsync(Guid? schoolId, CancellationToken cancellationToken = default);
    Task<CourseOfferingDto> CreateCourseOfferingAsync(CreateUpdateCourseOfferingDto dto, CancellationToken cancellationToken = default);
    Task<CourseOfferingDto> UpdateCourseOfferingAsync(Guid id, CreateUpdateCourseOfferingDto dto, CancellationToken cancellationToken = default);
    Task DeleteCourseOfferingAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PublicSessionDto>> GetPublicSessionsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PublicSchoolDto>> GetPublicSchoolsAsync(CancellationToken cancellationToken = default);
    Task<PublicAdmitCardDto?> LookupAdmitCardAsync(string enrollmentNo, Guid? sessionId = null, Guid? schoolId = null, CancellationToken cancellationToken = default);
    Task<PublicExamResultDto?> LookupExamResultAsync(string enrollmentNo, Guid? sessionId = null, Guid? schoolId = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PublicCourseOfferingDto>> GetPublicCourseOfferingsAsync(Guid? schoolId, CancellationToken cancellationToken = default);
}
