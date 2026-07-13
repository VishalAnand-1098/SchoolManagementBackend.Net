using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Business.DTOs.SchoolAdmin;

public class SchoolDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string District { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string? ContactPhone { get; set; }
    public string? ContactEmail { get; set; }
    public string? LogoUrl { get; set; }
    public bool HasLogo { get; set; }
    public EntityStatus Status { get; set; }
}

public class CreateUpdateSchoolDto
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string District { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string? ContactPhone { get; set; }
    public string? ContactEmail { get; set; }
    public string? LogoUrl { get; set; }
    public EntityStatus Status { get; set; } = EntityStatus.Active;
}

public class AcademicSessionDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Year { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public bool IsCurrent { get; set; }
    public EntityStatus Status { get; set; }
}

public class CreateUpdateSessionDto
{
    public string Name { get; set; } = string.Empty;
    public int Year { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public bool IsCurrent { get; set; }
    public EntityStatus Status { get; set; } = EntityStatus.Active;
}

public class AcademicClassDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public EntityStatus Status { get; set; }
}

public class CreateUpdateClassDto
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public EntityStatus Status { get; set; } = EntityStatus.Active;
}

public class SubjectDto
{
    public Guid Id { get; set; }
    public Guid ClassId { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int MaxMarks { get; set; }
    public EntityStatus Status { get; set; }
}

public class CreateUpdateSubjectDto
{
    public Guid ClassId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public int MaxMarks { get; set; } = 100;
    public EntityStatus Status { get; set; } = EntityStatus.Active;
}

public class StudentDto
{
    public Guid Id { get; set; }
    public string EnrollmentNo { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? FatherName { get; set; }
    public string? MotherName { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? Nationality { get; set; }
    public string? PhotoUrl { get; set; }
    public Guid SchoolId { get; set; }
    public string SchoolName { get; set; } = string.Empty;
    public Guid ClassId { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public Guid SessionId { get; set; }
    public string SessionName { get; set; } = string.Empty;
    public EntityStatus Status { get; set; }
    public bool HasAdmitCard { get; set; }
    public bool AdmitCardPublished { get; set; }
    public bool HasResult { get; set; }
    public bool ResultPublished { get; set; }
    public bool HasPhoto { get; set; }
}

public class CreateUpdateStudentDto
{
    public string EnrollmentNo { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? FatherName { get; set; }
    public string? MotherName { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? Nationality { get; set; }
    public string? PhotoUrl { get; set; }
    public Guid SchoolId { get; set; }
    public Guid ClassId { get; set; }
    public Guid SessionId { get; set; }
    public EntityStatus Status { get; set; } = EntityStatus.Active;
}

public class StudentFilterParams
{
    public Guid? SchoolId { get; set; }
    public Guid? ClassId { get; set; }
    public Guid? SessionId { get; set; }
    public string? Search { get; set; }
}

public class AdmitCardSubjectDto
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}

public class AdmitCardDto
{
    public Guid Id { get; set; }
    public Guid StudentId { get; set; }
    public Guid SchoolId { get; set; }
    public string EnrollmentNo { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string? FatherName { get; set; }
    public string? MotherName { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? PhotoUrl { get; set; }
    public string SchoolName { get; set; } = string.Empty;
    public string SchoolCode { get; set; } = string.Empty;
    public string? SchoolLogoUrl { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public string SessionName { get; set; } = string.Empty;
    public string? HallTicketNo { get; set; }
    public string? ExamCenter { get; set; }
    public string? ExamCenterCode { get; set; }
    public string? ExamCenterAddress { get; set; }
    public DateOnly? ExamDate { get; set; }
    public string? Instructions { get; set; }
    public bool IsPublished { get; set; }
    public DateTime? PublishedDate { get; set; }
    public List<AdmitCardSubjectDto> Subjects { get; set; } = [];
}

public class CreateUpdateAdmitCardDto
{
    public Guid StudentId { get; set; }
    public string? HallTicketNo { get; set; }
    public string? ExamCenter { get; set; }
    public string? ExamCenterCode { get; set; }
    public string? ExamCenterAddress { get; set; }
    public DateOnly? ExamDate { get; set; }
    public string? Instructions { get; set; }
    public string? PhotoUrl { get; set; }
}

public class ResultSubjectDto
{
    public Guid SubjectId { get; set; }
    public string SubjectName { get; set; } = string.Empty;
    public string SubjectCode { get; set; } = string.Empty;
    public int MaxMarks { get; set; }
    public decimal? TheoryMarks { get; set; }
    public decimal? PracticalMarks { get; set; }
    public decimal ObtainedMarks { get; set; }
    public string? Grade { get; set; }
}

public class ExamResultDto
{
    public Guid Id { get; set; }
    public Guid StudentId { get; set; }
    public Guid SchoolId { get; set; }
    public string EnrollmentNo { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string? FatherName { get; set; }
    public string? MotherName { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? Nationality { get; set; }
    public string? PhotoUrl { get; set; }
    public string SchoolName { get; set; } = string.Empty;
    public string SchoolCode { get; set; } = string.Empty;
    public string? SchoolLogoUrl { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public string SessionName { get; set; } = string.Empty;
    public string? HallTicketNo { get; set; }
    public string? ExamCenterCode { get; set; }
    public DateOnly? ExamDate { get; set; }
    public decimal TotalMarks { get; set; }
    public decimal ObtainedMarks { get; set; }
    public decimal Percentage { get; set; }
    public string? Division { get; set; }
    public string ResultStatus { get; set; } = string.Empty;
    public bool IsPublished { get; set; }
    public DateTime? PublishedDate { get; set; }
    public List<ResultSubjectDto> Subjects { get; set; } = [];
}

public class CreateUpdateExamResultDto
{
    public Guid StudentId { get; set; }
    public string ResultStatus { get; set; } = "Pass";
    public List<ResultSubjectInputDto> Subjects { get; set; } = [];
}

public class ResultSubjectInputDto
{
    public Guid SubjectId { get; set; }
    public decimal? TheoryMarks { get; set; }
    public decimal? PracticalMarks { get; set; }
    public decimal ObtainedMarks { get; set; }
    public string? Grade { get; set; }
}

public class DashboardStatsDto
{
    public int TotalSchools { get; set; }
    public int TotalStudents { get; set; }
    public int TotalClasses { get; set; }
    public int TotalSubjects { get; set; }
    public int TotalSessions { get; set; }
    public int PublishedResults { get; set; }
    public int PublishedAdmitCards { get; set; }
}

public class PublicSessionDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsCurrent { get; set; }
}

public class PublicSchoolDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string District { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
}

public class PublicAdmitCardDto
{
    public string EnrollmentNo { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string? FatherName { get; set; }
    public string? MotherName { get; set; }
    public string? Gender { get; set; }
    public string SchoolName { get; set; } = string.Empty;
    public string SchoolCode { get; set; } = string.Empty;
    public string? SchoolLogoUrl { get; set; }
    public string? SchoolAddress { get; set; }
    public string? SchoolDistrict { get; set; }
    public string? SchoolState { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public string SessionName { get; set; } = string.Empty;
    public string? HallTicketNo { get; set; }
    public string? ExamCenter { get; set; }
    public string? ExamCenterCode { get; set; }
    public string? ExamCenterAddress { get; set; }
    public DateOnly? ExamDate { get; set; }
    public string? Instructions { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? PhotoUrl { get; set; }
    public List<AdmitCardSubjectDto> Subjects { get; set; } = [];
}

public class CourseOfferingDto
{
    public Guid Id { get; set; }
    public Guid SchoolId { get; set; }
    public string SchoolName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string? ClassLevel { get; set; }
    public string? Duration { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsPublished { get; set; }
    public EntityStatus Status { get; set; }
}

public class CreateUpdateCourseOfferingDto
{
    public Guid SchoolId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string? ClassLevel { get; set; }
    public string? Duration { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsPublished { get; set; } = true;
    public EntityStatus Status { get; set; } = EntityStatus.Active;
}

public class PublicCourseOfferingDto
{
    public Guid Id { get; set; }
    public string SchoolName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string? ClassLevel { get; set; }
    public string? Duration { get; set; }
    public int DisplayOrder { get; set; }
}

public class PublicExamResultDto
{
    public string EnrollmentNo { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string? FatherName { get; set; }
    public string? MotherName { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? Nationality { get; set; }
    public string? PhotoUrl { get; set; }
    public string SchoolName { get; set; } = string.Empty;
    public string SchoolCode { get; set; } = string.Empty;
    public string? SchoolLogoUrl { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public string SessionName { get; set; } = string.Empty;
    public string? HallTicketNo { get; set; }
    public string? ExamCenterCode { get; set; }
    public DateOnly? ExamDate { get; set; }
    public decimal TotalMarks { get; set; }
    public decimal ObtainedMarks { get; set; }
    public decimal Percentage { get; set; }
    public string? Division { get; set; }
    public string ResultStatus { get; set; } = string.Empty;
    public List<ResultSubjectDto> Subjects { get; set; } = [];
}
