using System.ComponentModel.DataAnnotations;

namespace SchoolManagement.Business.DTOs.Pragyan;

// ---------- Auth ----------
public class PragyanLoginRequestDto
{
    [Required, MaxLength(100)] public string Username { get; set; } = string.Empty;
    [Required, MaxLength(100)] public string Password { get; set; } = string.Empty;
}

public class PragyanLoginResponseDto
{
    public string AccessToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public PragyanAdminDto Admin { get; set; } = new();
}

public class PragyanAdminDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string? Email { get; set; }
    public DateTime? LastLoginAt { get; set; }
}

public class PragyanChangePasswordDto
{
    [Required] public string CurrentPassword { get; set; } = string.Empty;
    [Required, MinLength(8), MaxLength(100)] public string NewPassword { get; set; } = string.Empty;
}

// ---------- Dashboard ----------
public class PragyanDashboardStatsDto
{
    public int TotalStudents { get; set; }
    public int ActiveStudents { get; set; }
    public int StudentsAddedThisMonth { get; set; }
    public int TotalEnquiries { get; set; }
    public int UnreadEnquiries { get; set; }
    public IReadOnlyList<PragyanCountDto> StudentsByCourse { get; set; } = [];
    public IReadOnlyList<PragyanStudentDto> RecentStudents { get; set; } = [];
}

public record PragyanCountDto(string Label, int Count);

// ---------- Students ----------
public class PragyanStudentDto
{
    public Guid Id { get; set; }
    public string EnrollmentNo { get; set; } = string.Empty;
    public string? RollNo { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string? FatherName { get; set; }
    public string? MotherName { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? Category { get; set; }
    public string? Mobile { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Pincode { get; set; }
    public string Course { get; set; } = string.Empty;
    public string? Branch { get; set; }
    public string? Session { get; set; }
    public string? Semester { get; set; }
    public DateTime? AdmissionDate { get; set; }
    public string Status { get; set; } = "Active";
    public string? Remarks { get; set; }
    public string? Examination { get; set; }
    public string? ResultStatus { get; set; }
    public int? MaximumMarks { get; set; }
    public int? ObtainedMarks { get; set; }
    public string? Division { get; set; }
    public bool HasPhoto { get; set; }
    public bool EnrollmentVerified { get; set; }
    public DateTime? EnrollmentVerifiedAt { get; set; }
    /// <summary>Only filled when a single student is requested (not in lists).</summary>
    public string? PhotoData { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
}

public class PragyanStudentUpsertDto
{
    [Required, MaxLength(50)] public string EnrollmentNo { get; set; } = string.Empty;
    [MaxLength(50)] public string? RollNo { get; set; }
    [Required, MaxLength(200)] public string StudentName { get; set; } = string.Empty;
    [MaxLength(200)] public string? FatherName { get; set; }
    [MaxLength(200)] public string? MotherName { get; set; }
    public DateTime? DateOfBirth { get; set; }
    [MaxLength(20)] public string? Gender { get; set; }
    [MaxLength(30)] public string? Category { get; set; }
    [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Mobile must be a 10-digit number.")]
    public string? Mobile { get; set; }
    [EmailAddress, MaxLength(200)] public string? Email { get; set; }
    [MaxLength(500)] public string? Address { get; set; }
    [MaxLength(100)] public string? City { get; set; }
    [MaxLength(100)] public string? State { get; set; }
    [RegularExpression(@"^[0-9]{6}$", ErrorMessage = "Pincode must be a 6-digit number.")]
    public string? Pincode { get; set; }
    [Required, MaxLength(150)] public string Course { get; set; } = string.Empty;
    [MaxLength(150)] public string? Branch { get; set; }
    [MaxLength(20)] public string? Session { get; set; }
    [MaxLength(20)] public string? Semester { get; set; }
    public DateTime? AdmissionDate { get; set; }
    [Required, MaxLength(30)] public string Status { get; set; } = "Active";
    [MaxLength(1000)] public string? Remarks { get; set; }

    // Examination result
    [MaxLength(200)] public string? Examination { get; set; }
    [MaxLength(30)] public string? ResultStatus { get; set; }
    [Range(1, 100000, ErrorMessage = "Maximum marks must be greater than 0.")] public int? MaximumMarks { get; set; }
    [Range(0, 100000, ErrorMessage = "Obtained marks cannot be negative.")] public int? ObtainedMarks { get; set; }
    [MaxLength(50)] public string? Division { get; set; }

    public bool EnrollmentVerified { get; set; }

    /// <summary>data:image/jpeg|png|webp;base64,... (max ~300 KB). Null removes the photo.</summary>
    [MaxLength(PragyanLimits.MaxPhotoDataLength, ErrorMessage = "Photo is too large. Please use a smaller image.")]
    public string? PhotoData { get; set; }
}

public static class PragyanLimits
{
    public const int MaxPhotoDataLength = 400_000;
}

// ---------- Public examination result lookup ----------
public class PragyanCaptchaDto
{
    public string CaptchaId { get; set; } = string.Empty;
    /// <summary>SVG image as a data URL.</summary>
    public string Image { get; set; } = string.Empty;
}

public class PragyanResultRequestDto
{
    [Required, MaxLength(50)] public string EnrollmentNo { get; set; } = string.Empty;
    [Required, MaxLength(50)] public string RollNo { get; set; } = string.Empty;
    [Required] public DateTime? DateOfBirth { get; set; }
    [Required] public string CaptchaId { get; set; } = string.Empty;
    [Required, MaxLength(10)] public string CaptchaAnswer { get; set; } = string.Empty;
}

public class PragyanEnrollmentVerifyRequestDto
{
    [Required, MaxLength(50)] public string EnrollmentNo { get; set; } = string.Empty;
    [Required] public DateTime? DateOfBirth { get; set; }
    [Required] public string CaptchaId { get; set; } = string.Empty;
    [Required, MaxLength(10)] public string CaptchaAnswer { get; set; } = string.Empty;
}

public class PragyanEnrollmentVerificationDto
{
    public string StudentName { get; set; } = string.Empty;
    public string EnrollmentNo { get; set; } = string.Empty;
    public string Course { get; set; } = string.Empty;
    /// <summary>The student's Session, e.g. 2024–2025.</summary>
    public string? AcademicYear { get; set; }
    public DateTime? VerifiedAt { get; set; }
}

public class PragyanResultDto
{
    public string StudentName { get; set; } = string.Empty;
    public string? FatherName { get; set; }
    public string EnrollmentNo { get; set; } = string.Empty;
    public string RollNo { get; set; } = string.Empty;
    public string Course { get; set; } = string.Empty;
    public string? Examination { get; set; }
    public string ResultStatus { get; set; } = string.Empty;
    public int? MaximumMarks { get; set; }
    public int? ObtainedMarks { get; set; }
    public string? Division { get; set; }
    public string? PhotoData { get; set; }
}

public class PragyanStudentQuery
{
    public string? Search { get; set; }
    public string? Course { get; set; }
    public string? Status { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class PragyanPagedResult<T>
{
    public IReadOnlyList<T> Items { get; set; } = [];
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}

// ---------- Contact Us ----------
public class PragyanContactRequestDto
{
    [Required, MaxLength(200)] public string Name { get; set; } = string.Empty;
    [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Mobile must be a 10-digit number.")]
    public string? Phone { get; set; }
    [Required, EmailAddress, MaxLength(200)] public string Email { get; set; } = string.Empty;
    [Required, MaxLength(200)] public string Subject { get; set; } = string.Empty;
    [Required, MaxLength(4000)] public string Message { get; set; } = string.Empty;
}

public class PragyanContactMessageDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedDate { get; set; }
}
