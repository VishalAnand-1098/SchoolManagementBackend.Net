using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SchoolManagement.Business.DTOs.Auth;
using SchoolManagement.Business.Interfaces;
using SchoolManagement.Business.Settings;
using SchoolManagement.Domain.Entities;
using SchoolManagement.Domain.Enums;
using SchoolManagement.Domain.Exceptions;
using SchoolManagement.Domain.Interfaces;

namespace SchoolManagement.Business.Services;

public class AuthService(
    IUnitOfWork unitOfWork,
    ITokenService tokenService,
    IMapper mapper,
    ICaptchaService captchaService,
    IOptions<JwtSettings> jwtOptions) : IAuthService
{
    private readonly JwtSettings _jwtSettings = jwtOptions.Value;

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        if (!captchaService.Validate(request.CaptchaId, request.CaptchaAnswer))
            throw new BadRequestException("Invalid or expired captcha. Please try again.");

        var user = await unitOfWork.Users.Query()
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower(), cancellationToken);

        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("Invalid email or password.");
        }

        if (user.Status != EntityStatus.Active)
        {
            throw new ForbiddenException("Your account is inactive. Contact administrator.");
        }

        var roles = user.UserRoles.Select(ur => ur.Role.Name).ToList();
        if (roles.Contains(AppRoles.PublicUser) && !roles.Contains(AppRoles.SuperAdmin) && !roles.Contains(AppRoles.SchoolAdmin))
            throw new ForbiddenException("Public users cannot access the admin panel.");

        return await BuildAuthResponseAsync(user, cancellationToken);
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken = default)
    {
        var emailExists = await unitOfWork.Users.Query()
            .AnyAsync(u => u.Email.ToLower() == request.Email.ToLower(), cancellationToken);

        if (emailExists)
        {
            throw new AppException("Email is already registered.");
        }

        var role = await unitOfWork.Roles.FirstOrDefaultAsync(
            r => r.Name == request.Role, cancellationToken);

        if (role is null)
        {
            throw new BadRequestException($"Role '{request.Role}' does not exist.");
        }

        var user = new ApplicationUser
        {
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            SchoolId = request.SchoolId,
            Status = EntityStatus.Active
        };

        await unitOfWork.Users.AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await unitOfWork.AddUserRoleAsync(new ApplicationUserRole
        {
            UserId = user.Id,
            RoleId = role.Id
        }, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        user = await unitOfWork.Users.Query()
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstAsync(u => u.Id == user.Id, cancellationToken);

        return await BuildAuthResponseAsync(user, cancellationToken);
    }

    public async Task<AuthResponseDto> RefreshTokenAsync(
        RefreshTokenRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var userId = tokenService.GetUserIdFromExpiredToken(request.AccessToken)
            ?? throw new UnauthorizedException("Invalid access token.");

        var storedToken = await unitOfWork.RefreshTokens.FirstOrDefaultAsync(
            t => t.Token == request.RefreshToken && t.UserId == userId, cancellationToken)
            ?? throw new UnauthorizedException("Invalid refresh token.");

        if (!storedToken.IsActive)
        {
            throw new UnauthorizedException("Refresh token is expired or revoked.");
        }

        storedToken.RevokedAt = DateTime.UtcNow;
        unitOfWork.RefreshTokens.Update(storedToken);

        var user = await unitOfWork.Users.Query()
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
            ?? throw new NotFoundException("User not found.");

        var response = await BuildAuthResponseAsync(user, cancellationToken);
        storedToken.ReplacedByToken = response.RefreshToken;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return response;
    }

    public async Task RevokeTokenAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        var storedToken = await unitOfWork.RefreshTokens.FirstOrDefaultAsync(
            t => t.Token == refreshToken, cancellationToken)
            ?? throw new NotFoundException("Refresh token not found.");

        storedToken.RevokedAt = DateTime.UtcNow;
        unitOfWork.RefreshTokens.Update(storedToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<UserDto> GetCurrentUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await unitOfWork.Users.Query()
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
            ?? throw new NotFoundException("User not found.");

        return mapper.Map<UserDto>(user);
    }

    private async Task<AuthResponseDto> BuildAuthResponseAsync(
        ApplicationUser user,
        CancellationToken cancellationToken)
    {
        var roles = user.UserRoles.Select(ur => ur.Role.Name).ToList();
        var accessToken = tokenService.GenerateAccessToken(user, roles);
        var refreshToken = tokenService.GenerateRefreshToken(user.Id);

        await unitOfWork.RefreshTokens.AddAsync(refreshToken, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken.Token,
            AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
            User = mapper.Map<UserDto>(user)
        };
    }
}
