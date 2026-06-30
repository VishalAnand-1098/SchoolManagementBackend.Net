using Microsoft.Extensions.DependencyInjection;
using SchoolManagement.Domain.Interfaces;
using SchoolManagement.Repository.Repositories;

namespace SchoolManagement.Repository;

public static class DependencyInjection
{
    public static IServiceCollection AddRepositoryLayer(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        return services;
    }
}
