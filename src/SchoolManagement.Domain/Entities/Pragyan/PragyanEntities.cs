using SchoolManagement.Domain.Common;

namespace SchoolManagement.Domain.Entities.Pragyan;

/// <summary>Admin user for the Pragyan International University website (separate from ApplicationUser).</summary>
public class PragyanAdmin : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginAt { get; set; }
}

/// <summary>Student record entered by a Pragyan admin (separate from the open-schooling Student table).</summary>
public class PragyanStudent : BaseEntity
{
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
}

/// <summary>Enquiry submitted from the Pragyan "Contact Us" page.</summary>
public class PragyanContactMessage : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
}
