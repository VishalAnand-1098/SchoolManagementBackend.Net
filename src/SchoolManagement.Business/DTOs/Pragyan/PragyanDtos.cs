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
