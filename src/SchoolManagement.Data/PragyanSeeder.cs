using Microsoft.EntityFrameworkCore;
using SchoolManagement.Data.Context;
using SchoolManagement.Domain.Entities.Pragyan;

namespace SchoolManagement.Data;

public static class PragyanSeeder
{
    public const string DefaultAdminUsername = "admin";
    public const string DefaultAdminPassword = "Pragyan@123";

    /// <summary>Creates the default Pragyan admin if the Pragyan admin table is empty.</summary>
    public static async Task SeedPragyanAsync(ApplicationDbContext context)
    {
        if (await context.PragyanAdmins.IgnoreQueryFilters().AnyAsync())
            return;

        await context.PragyanAdmins.AddAsync(new PragyanAdmin
        {
            FullName = "Pragyan Administrator",
            Username = DefaultAdminUsername,
            Email = "admin@piu.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(DefaultAdminPassword),
            IsActive = true
        });
        await context.SaveChangesAsync();
    }
}
