using SchoolManagement.Data.Context;
using SchoolManagement.Domain.Common;
using SchoolManagement.Domain.Entities;
using SchoolManagement.Domain.Interfaces;

namespace SchoolManagement.Repository.Repositories;

public class UnitOfWork(ApplicationDbContext context) : IUnitOfWork
{
    private readonly Dictionary<Type, object> _repositories = new();

    private IGenericRepository<ApplicationUser>? _users;
    private IGenericRepository<ApplicationRole>? _roles;
    private IGenericRepository<RefreshToken>? _refreshTokens;

    public IGenericRepository<ApplicationUser> Users
        => _users ??= new GenericRepository<ApplicationUser>(context);

    public IGenericRepository<ApplicationRole> Roles
        => _roles ??= new GenericRepository<ApplicationRole>(context);

    public IGenericRepository<RefreshToken> RefreshTokens
        => _refreshTokens ??= new GenericRepository<RefreshToken>(context);

    public IGenericRepository<T> Repository<T>() where T : BaseEntity
    {
        var type = typeof(T);
        if (_repositories.TryGetValue(type, out var repository))
        {
            return (IGenericRepository<T>)repository;
        }

        var instance = new GenericRepository<T>(context);
        _repositories[type] = instance;
        return instance;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => context.SaveChangesAsync(cancellationToken);

    public async Task AddUserRoleAsync(ApplicationUserRole userRole, CancellationToken cancellationToken = default)
        => await context.UserRoles.AddAsync(userRole, cancellationToken);

    public void Dispose() => context.Dispose();
}
