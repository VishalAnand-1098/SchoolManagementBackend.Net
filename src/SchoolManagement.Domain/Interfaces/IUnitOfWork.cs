using SchoolManagement.Domain.Common;
using SchoolManagement.Domain.Entities;

namespace SchoolManagement.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IGenericRepository<ApplicationUser> Users { get; }
    IGenericRepository<ApplicationRole> Roles { get; }
    IGenericRepository<RefreshToken> RefreshTokens { get; }

    IGenericRepository<T> Repository<T>() where T : BaseEntity;
    Task AddUserRoleAsync(ApplicationUserRole userRole, CancellationToken cancellationToken = default);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
