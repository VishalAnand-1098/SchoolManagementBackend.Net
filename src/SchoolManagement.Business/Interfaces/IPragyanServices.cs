using SchoolManagement.Business.DTOs.Pragyan;

namespace SchoolManagement.Business.Interfaces;

public interface IPragyanAdminService
{
    Task<PragyanLoginResponseDto> LoginAsync(PragyanLoginRequestDto request, CancellationToken ct);
    Task<PragyanAdminDto> GetProfileAsync(Guid adminId, CancellationToken ct);
    Task ChangePasswordAsync(Guid adminId, PragyanChangePasswordDto dto, CancellationToken ct);
    Task<PragyanDashboardStatsDto> GetDashboardStatsAsync(CancellationToken ct);
}

public interface IPragyanStudentService
{
    Task<PragyanPagedResult<PragyanStudentDto>> GetStudentsAsync(PragyanStudentQuery query, CancellationToken ct);
    Task<PragyanStudentDto> GetStudentAsync(Guid id, CancellationToken ct);
    Task<PragyanStudentDto> CreateStudentAsync(PragyanStudentUpsertDto dto, CancellationToken ct);
    Task<PragyanStudentDto> UpdateStudentAsync(Guid id, PragyanStudentUpsertDto dto, CancellationToken ct);
    Task DeleteStudentAsync(Guid id, CancellationToken ct);

    // Public examination result lookup
    PragyanCaptchaDto CreateResultCaptcha();
    Task<PragyanResultDto> GetResultAsync(PragyanResultRequestDto request, CancellationToken ct);

    // Enrollment verification
    Task<PragyanStudentDto> SetEnrollmentVerifiedAsync(Guid id, bool verified, CancellationToken ct);
    Task<PragyanEnrollmentVerificationDto> VerifyEnrollmentAsync(PragyanEnrollmentVerifyRequestDto request, CancellationToken ct);
}

public interface IPragyanContactService
{
    Task SubmitAsync(PragyanContactRequestDto dto, CancellationToken ct);
    Task<PragyanPagedResult<PragyanContactMessageDto>> GetMessagesAsync(bool? unreadOnly, int page, int pageSize, CancellationToken ct);
    Task SetReadAsync(Guid id, bool isRead, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
}
