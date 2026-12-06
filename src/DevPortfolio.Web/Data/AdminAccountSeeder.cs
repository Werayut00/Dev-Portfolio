using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace DevPortfolio.Web.Data;

public static class AdminAccountSeeder
{
    public const string AdminRoleName = "Admin";

    public static async Task<(bool Succeeded, string Message)> SeedAdminAsync(
        RoleManager<IdentityRole> roleManager,
        UserManager<IdentityUser> userManager,
        IConfiguration configuration)
    {
        var email = configuration["AdminSeed:Email"]?.Trim();
        var password = configuration["AdminSeed:Password"];

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return (false,
                "AdminSeed:Email and AdminSeed:Password must be configured via User Secrets or environment variables.");
        }

        if (!await roleManager.RoleExistsAsync(AdminRoleName))
        {
            var roleResult = await roleManager.CreateAsync(new IdentityRole(AdminRoleName));
            if (!roleResult.Succeeded)
            {
                return (false, string.Join("; ", roleResult.Errors.Select(e => e.Description)));
            }
        }

        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(user, password);
            if (!createResult.Succeeded)
            {
                return (false, string.Join("; ", createResult.Errors.Select(e => e.Description)));
            }
        }

        if (!await userManager.IsInRoleAsync(user, AdminRoleName))
        {
            var addRoleResult = await userManager.AddToRoleAsync(user, AdminRoleName);
            if (!addRoleResult.Succeeded)
            {
                return (false, string.Join("; ", addRoleResult.Errors.Select(e => e.Description)));
            }
        }

        return (true, $"Admin account '{email}' is configured in role '{AdminRoleName}'.");
    }
}
