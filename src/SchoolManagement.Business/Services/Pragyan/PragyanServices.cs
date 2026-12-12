using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SchoolManagement.Business.DTOs.Pragyan;
using SchoolManagement.Business.Interfaces;
using SchoolManagement.Business.Settings;
using SchoolManagement.Domain.Entities.Pragyan;
using SchoolManagement.Domain.Enums;
using SchoolManagement.Domain.Exceptions;
using SchoolManagement.Domain.Interfaces;

namespace SchoolManagement.Business.Services.Pragyan;

/// <summary>JWT values specific to the Pragyan website. Same signing key/issuer, different audience.</summary>
public static class PragyanJwt
{
    public const string Audience = "PragyanClient";
    public const int AccessTokenHours = 8;
}

public class PragyanAdminService(IUnitOfWork uow, IOptions<JwtSettings> jwtOptions) : IPragyanAdminService
{
    private readonly JwtSettings _jwt = jwtOptions.Value;
    private IGenericRepository<PragyanAdmin> Admins => uow.Repository<PragyanAdmin>();

    public async Task<PragyanLoginResponseDto> LoginAsync(PragyanLoginRequestDto request, CancellationToken ct)
    {
        var username = request.Username.Trim().ToLowerInvariant();
        var admin = await Admins.Query().FirstOrDefaultAsync(a => a.Username.ToLower() == username, ct);

        if (admin is null || !BCrypt.Net.BCrypt.Verify(request.Password, admin.PasswordHash))
            throw new UnauthorizedException("Invalid username or password.");
        if (!admin.IsActive)
            throw new ForbiddenException("This admin account is disabled.");

        admin.LastLoginAt = DateTime.UtcNow;
        Admins.Update(admin);
        await uow.SaveChangesAsync(ct);

        var expires = DateTime.UtcNow.AddHours(PragyanJwt.AccessTokenHours);
        return new PragyanLoginResponseDto
        {
            AccessToken = CreateToken(admin, expires),
            ExpiresAt = expires,
            Admin = ToDto(admin)
        };
    }

    public async Task<PragyanAdminDto> GetProfileAsync(Guid adminId, CancellationToken ct)
        => ToDto(await Admins.GetByIdAsync(adminId, ct) ?? throw new NotFoundException("Admin not found."));

    public async Task ChangePasswordAsync(Guid adminId, PragyanChangePasswordDto dto, CancellationToken ct)
    {
        var admin = await Admins.GetByIdAsync(adminId, ct) ?? throw new NotFoundException("Admin not found.");
        if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, admin.PasswordHash))
            throw new BadRequestException("Current password is incorrect.");

        admin.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        Admins.Update(admin);
        await uow.SaveChangesAsync(ct);
    }

    public async Task<PragyanDashboardStatsDto> GetDashboardStatsAsync(CancellationToken ct)
    {
        var students = uow.Repository<PragyanStudent>().Query();
        var messages = uow.Repository<PragyanContactMessage>().Query();
        var monthStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        var byCourse = await students
            .GroupBy(s => s.Course)
            .Select(g => new { g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .ToListAsync(ct);

        var recent = await students.OrderByDescending(s => s.CreatedDate).Take(5).ToListAsync(ct);

        return new PragyanDashboardStatsDto
        {
            TotalStudents = await students.CountAsync(ct),
            ActiveStudents = await students.CountAsync(s => s.Status == "Active", ct),
            StudentsAddedThisMonth = await students.CountAsync(s => s.CreatedDate >= monthStart, ct),
            TotalEnquiries = await messages.CountAsync(ct),
            UnreadEnquiries = await messages.CountAsync(m => !m.IsRead, ct),
            StudentsByCourse = byCourse.Select(x => new PragyanCountDto(x.Key, x.Count)).ToList(),
            RecentStudents = recent.Select(s => PragyanStudentService.ToDto(s)).ToList()
        };
    }

    private string CreateToken(PragyanAdmin admin, DateTime expires)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, admin.Id.ToString()),
            new Claim(ClaimTypes.Name, admin.FullName),
            new Claim("username", admin.Username),
            new Claim(ClaimTypes.Role, AppRoles.PragyanAdmin),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Secret));
        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: PragyanJwt.Audience,
            claims: claims,
            expires: expires,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static PragyanAdminDto ToDto(PragyanAdmin a) => new()
    {
        Id = a.Id,
        FullName = a.FullName,
        Username = a.Username,
        Email = a.Email,
        LastLoginAt = a.LastLoginAt
    };
}

public class PragyanStudentService(IUnitOfWork uow) : IPragyanStudentService
{
    private IGenericRepository<PragyanStudent> Students => uow.Repository<PragyanStudent>();

    public async Task<PragyanPagedResult<PragyanStudentDto>> GetStudentsAsync(PragyanStudentQuery q, CancellationToken ct)
    {
        var page = Math.Max(1, q.Page);
        var pageSize = Math.Clamp(q.PageSize, 1, 100);
        var query = Students.Query();

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var term = q.Search.Trim().ToLower();
            query = query.Where(s =>
                s.StudentName.ToLower().Contains(term) ||
                s.EnrollmentNo.ToLower().Contains(term) ||
                s.Course.ToLower().Contains(term) ||
                (s.RollNo != null && s.RollNo.ToLower().Contains(term)) ||
                (s.Mobile != null && s.Mobile.Contains(term)) ||
                (s.FatherName != null && s.FatherName.ToLower().Contains(term)));
        }
        if (!string.IsNullOrWhiteSpace(q.Course))
            query = query.Where(s => s.Course == q.Course);
        if (!string.IsNullOrWhiteSpace(q.Status))
            query = query.Where(s => s.Status == q.Status);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(s => s.CreatedDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PragyanPagedResult<PragyanStudentDto>
        {
            Items = items.Select(s => ToDto(s)).ToList(),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<PragyanStudentDto> GetStudentAsync(Guid id, CancellationToken ct)
        => ToDto(await Students.GetByIdAsync(id, ct) ?? throw new NotFoundException("Student not found."), includePhoto: true);

    public async Task<PragyanStudentDto> CreateStudentAsync(PragyanStudentUpsertDto dto, CancellationToken ct)
    {
        Validate(dto);
        await EnsureEnrollmentUniqueAsync(dto.EnrollmentNo, null, ct);
        var entity = new PragyanStudent();
        Apply(entity, dto);
        await Students.AddAsync(entity, ct);
        await uow.SaveChangesAsync(ct);
        return ToDto(entity, includePhoto: true);
    }

    public async Task<PragyanStudentDto> UpdateStudentAsync(Guid id, PragyanStudentUpsertDto dto, CancellationToken ct)
    {
        var entity = await Students.GetByIdAsync(id, ct) ?? throw new NotFoundException("Student not found.");
        Validate(dto);
        await EnsureEnrollmentUniqueAsync(dto.EnrollmentNo, id, ct);
        Apply(entity, dto);
        Students.Update(entity);
        await uow.SaveChangesAsync(ct);
        return ToDto(entity, includePhoto: true);
    }

    public async Task DeleteStudentAsync(Guid id, CancellationToken ct)
    {
        var entity = await Students.GetByIdAsync(id, ct) ?? throw new NotFoundException("Student not found.");
        entity.IsDeleted = true;
        Students.Update(entity);
        await uow.SaveChangesAsync(ct);
    }

    private static readonly string[] PhotoPrefixes =
        ["data:image/jpeg;base64,", "data:image/png;base64,", "data:image/webp;base64,"];

    private static void Validate(PragyanStudentUpsertDto d)
    {
        if (d.ObtainedMarks.HasValue && d.MaximumMarks.HasValue && d.ObtainedMarks > d.MaximumMarks)
            throw new BadRequestException("Obtained marks cannot be more than maximum marks.");
        if (!string.IsNullOrEmpty(d.PhotoData) && !PhotoPrefixes.Any(p => d.PhotoData.StartsWith(p, StringComparison.Ordinal)))
            throw new BadRequestException("Photo must be a JPG, PNG or WEBP image.");
    }

    public PragyanCaptchaDto CreateResultCaptcha() => PragyanCaptcha.Create();

    public async Task<PragyanResultDto> GetResultAsync(PragyanResultRequestDto r, CancellationToken ct)
    {
        if (!PragyanCaptcha.Validate(r.CaptchaId, r.CaptchaAnswer))
            throw new BadRequestException("Captcha does not match. Please try again with the new captcha.");

        var enrollment = r.EnrollmentNo.Trim().ToUpperInvariant();
        var roll = r.RollNo.Trim().ToUpper();
        var dob = DateTime.SpecifyKind(r.DateOfBirth!.Value.Date, DateTimeKind.Utc);

        var s = await Students.Query().FirstOrDefaultAsync(x =>
            x.EnrollmentNo == enrollment &&
            x.RollNo != null && x.RollNo.ToUpper() == roll &&
            x.DateOfBirth == dob, ct);

        if (s is null)
            throw new NotFoundException("No record found for the details entered. Please check your Enrollment No., Roll No. and Date of Birth.");
        if (string.IsNullOrWhiteSpace(s.ResultStatus))
            throw new NotFoundException("Your result has not been declared yet. Please check again later.");

        return new PragyanResultDto
        {
            StudentName = s.StudentName,
            FatherName = s.FatherName,
            EnrollmentNo = s.EnrollmentNo,
            RollNo = s.RollNo!,
            Course = s.Course,
            Examination = s.Examination,
            ResultStatus = s.ResultStatus,
            MaximumMarks = s.MaximumMarks,
            ObtainedMarks = s.ObtainedMarks,
            Division = s.Division,
            PhotoData = s.PhotoData
        };
    }

    public async Task<PragyanStudentDto> SetEnrollmentVerifiedAsync(Guid id, bool verified, CancellationToken ct)
    {
        var entity = await Students.GetByIdAsync(id, ct) ?? throw new NotFoundException("Student not found.");
        SetVerified(entity, verified);
        Students.Update(entity);
        await uow.SaveChangesAsync(ct);
        return ToDto(entity);
    }

    public async Task<PragyanEnrollmentVerificationDto> VerifyEnrollmentAsync(PragyanEnrollmentVerifyRequestDto r, CancellationToken ct)
    {
        if (!PragyanCaptcha.Validate(r.CaptchaId, r.CaptchaAnswer))
            throw new BadRequestException("Captcha does not match. Please try again with the new captcha.");

        var enrollment = r.EnrollmentNo.Trim().ToUpperInvariant();
        var dob = DateTime.SpecifyKind(r.DateOfBirth!.Value.Date, DateTimeKind.Utc);
        var s = await Students.Query().FirstOrDefaultAsync(x => x.EnrollmentNo == enrollment && x.DateOfBirth == dob, ct);

        if (s is null)
            throw new NotFoundException("No enrollment record found for the details entered. Please check your Enrollment No. and Date of Birth.");
        if (!s.EnrollmentVerified)
            throw new NotFoundException("This enrollment has not been verified yet. Please contact the University office.");

        return new PragyanEnrollmentVerificationDto
        {
            StudentName = s.StudentName,
            EnrollmentNo = s.EnrollmentNo,
            Course = s.Course,
            AcademicYear = s.Session,
            VerifiedAt = s.EnrollmentVerifiedAt
        };
    }

    private static void SetVerified(PragyanStudent e, bool verified)
    {
        if (verified && !e.EnrollmentVerified) e.EnrollmentVerifiedAt = DateTime.UtcNow;
        if (!verified) e.EnrollmentVerifiedAt = null;
        e.EnrollmentVerified = verified;
    }

    private async Task EnsureEnrollmentUniqueAsync(string enrollmentNo, Guid? excludeId, CancellationToken ct)
    {
        var no = enrollmentNo.Trim().ToUpperInvariant();
        var exists = await Students.Query()
            .AnyAsync(s => s.EnrollmentNo.ToUpper() == no && (excludeId == null || s.Id != excludeId), ct);
        if (exists)
            throw new BadRequestException($"Enrollment No. '{enrollmentNo.Trim()}' already exists.");
    }

    private static string? Clean(string? v) => string.IsNullOrWhiteSpace(v) ? null : v.Trim();

    private static DateTime? Utc(DateTime? d) => d.HasValue ? DateTime.SpecifyKind(d.Value.Date, DateTimeKind.Utc) : null;

    private static void Apply(PragyanStudent e, PragyanStudentUpsertDto d)
    {
        e.EnrollmentNo = d.EnrollmentNo.Trim().ToUpperInvariant();
        e.RollNo = Clean(d.RollNo);
        e.StudentName = d.StudentName.Trim();
        e.FatherName = Clean(d.FatherName);
        e.MotherName = Clean(d.MotherName);
        e.DateOfBirth = Utc(d.DateOfBirth);
        e.Gender = Clean(d.Gender);
        e.Category = Clean(d.Category);
        e.Mobile = Clean(d.Mobile);
        e.Email = Clean(d.Email)?.ToLowerInvariant();
        e.Address = Clean(d.Address);
        e.City = Clean(d.City);
        e.State = Clean(d.State);
        e.Pincode = Clean(d.Pincode);
        e.Course = d.Course.Trim();
        e.Branch = Clean(d.Branch);
        e.Session = Clean(d.Session);
        e.Semester = Clean(d.Semester);
        e.AdmissionDate = Utc(d.AdmissionDate);
        e.Status = d.Status.Trim();
        e.Remarks = Clean(d.Remarks);
        e.Examination = Clean(d.Examination);
        e.ResultStatus = Clean(d.ResultStatus)?.ToUpperInvariant();
        e.MaximumMarks = d.MaximumMarks;
        e.ObtainedMarks = d.ObtainedMarks;
        e.Division = Clean(d.Division);
        e.PhotoData = Clean(d.PhotoData);
        SetVerified(e, d.EnrollmentVerified);
    }

    internal static PragyanStudentDto ToDto(PragyanStudent s, bool includePhoto = false) => new()
    {
        Id = s.Id,
        EnrollmentNo = s.EnrollmentNo,
        RollNo = s.RollNo,
        StudentName = s.StudentName,
        FatherName = s.FatherName,
        MotherName = s.MotherName,
        DateOfBirth = s.DateOfBirth,
        Gender = s.Gender,
        Category = s.Category,
        Mobile = s.Mobile,
        Email = s.Email,
        Address = s.Address,
        City = s.City,
        State = s.State,
        Pincode = s.Pincode,
        Course = s.Course,
        Branch = s.Branch,
        Session = s.Session,
        Semester = s.Semester,
        AdmissionDate = s.AdmissionDate,
        Status = s.Status,
        Remarks = s.Remarks,
        Examination = s.Examination,
        ResultStatus = s.ResultStatus,
        MaximumMarks = s.MaximumMarks,
        ObtainedMarks = s.ObtainedMarks,
        Division = s.Division,
        HasPhoto = !string.IsNullOrEmpty(s.PhotoData),
        EnrollmentVerified = s.EnrollmentVerified,
        EnrollmentVerifiedAt = s.EnrollmentVerifiedAt,
        PhotoData = includePhoto ? s.PhotoData : null,
        CreatedDate = s.CreatedDate,
        UpdatedDate = s.UpdatedDate
    };
}

public class PragyanContactService(IUnitOfWork uow) : IPragyanContactService
{
    private IGenericRepository<PragyanContactMessage> Messages => uow.Repository<PragyanContactMessage>();

    public async Task SubmitAsync(PragyanContactRequestDto dto, CancellationToken ct)
    {
        await Messages.AddAsync(new PragyanContactMessage
        {
            Name = dto.Name.Trim(),
            Phone = string.IsNullOrWhiteSpace(dto.Phone) ? null : dto.Phone.Trim(),
            Email = dto.Email.Trim().ToLowerInvariant(),
            Subject = dto.Subject.Trim(),
            Message = dto.Message.Trim()
        }, ct);
        await uow.SaveChangesAsync(ct);
    }

    public async Task<PragyanPagedResult<PragyanContactMessageDto>> GetMessagesAsync(
        bool? unreadOnly, int page, int pageSize, CancellationToken ct)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var query = Messages.Query();
        if (unreadOnly == true) query = query.Where(m => !m.IsRead);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(m => m.CreatedDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(m => new PragyanContactMessageDto
            {
                Id = m.Id,
                Name = m.Name,
                Phone = m.Phone,
                Email = m.Email,
                Subject = m.Subject,
                Message = m.Message,
                IsRead = m.IsRead,
                CreatedDate = m.CreatedDate
            })
            .ToListAsync(ct);

        return new PragyanPagedResult<PragyanContactMessageDto>
        {
            Items = items, TotalCount = total, Page = page, PageSize = pageSize
        };
    }

    public async Task SetReadAsync(Guid id, bool isRead, CancellationToken ct)
    {
        var m = await Messages.GetByIdAsync(id, ct) ?? throw new NotFoundException("Enquiry not found.");
        m.IsRead = isRead;
        Messages.Update(m);
        await uow.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var m = await Messages.GetByIdAsync(id, ct) ?? throw new NotFoundException("Enquiry not found.");
        m.IsDeleted = true;
        Messages.Update(m);
        await uow.SaveChangesAsync(ct);
    }
}
