using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SchoolManagement.Business.Interfaces;
using SchoolManagement.Business.Mappings;
using SchoolManagement.Business.Services;
using SchoolManagement.Business.Settings;
using SchoolManagement.Business.Validators.Auth;

namespace SchoolManagement.Business;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLayer(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.AddAutoMapper(typeof(MappingProfile));
        services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICmsService, CmsService>();
        services.AddScoped<ISchoolAdminService, SchoolAdminService>();
        services.AddSingleton<ICaptchaService, CaptchaService>();

        // Pragyan International University website
        services.AddScoped<IPragyanAdminService, Services.Pragyan.PragyanAdminService>();
        services.AddScoped<IPragyanStudentService, Services.Pragyan.PragyanStudentService>();
        services.AddScoped<IPragyanContactService, Services.Pragyan.PragyanContactService>();
        return services;
    }
}
