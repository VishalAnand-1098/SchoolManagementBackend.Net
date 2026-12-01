using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SchoolManagement.Data.Context;
using SchoolManagement.Domain.Entities;
using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

        await context.Database.MigrateAsync();

        // Pragyan website data is independent of the open-schooling seed below.
        await PragyanSeeder.SeedPragyanAsync(context);

        if (await context.Roles.AnyAsync())
        {
            await CmsSeeder.SeedCmsAsync(context);
            await SchoolAdminSeeder.SeedSchoolAdminAsync(context);
            return;
        }

        var roles = new[]
        {
            new ApplicationRole { Name = AppRoles.SuperAdmin, Description = "System super administrator" },
            new ApplicationRole { Name = AppRoles.SchoolAdmin, Description = "School administrator" },
            new ApplicationRole { Name = AppRoles.Student, Description = "Enrolled student" },
            new ApplicationRole { Name = AppRoles.PublicUser, Description = "Public website user" }
        };

        await context.Roles.AddRangeAsync(roles);
        await context.SaveChangesAsync();

        var superAdminRole = await context.Roles.FirstAsync(r => r.Name == AppRoles.SuperAdmin);

        var superAdmin = new ApplicationUser
        {
            FullName = "Super Admin",
            Email = "superadmin@schoolmanagement.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            Status = EntityStatus.Active
        };

        await context.Users.AddAsync(superAdmin);
        await context.SaveChangesAsync();

        await context.UserRoles.AddAsync(new ApplicationUserRole
        {
            UserId = superAdmin.Id,
            RoleId = superAdminRole.Id
        });

        await context.SaveChangesAsync();
        logger.LogInformation("Database seeded with default roles and super admin user.");

        await CmsSeeder.SeedCmsAsync(context);
        logger.LogInformation("CMS content seeded.");

        await SchoolAdminSeeder.SeedSchoolAdminAsync(context);
        logger.LogInformation("School management data seeded.");
    }
}
