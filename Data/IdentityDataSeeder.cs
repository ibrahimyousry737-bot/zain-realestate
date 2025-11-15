using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Zain_Elhilaly.Models;

namespace Zain_Elhilaly.Data
{
    public static class IdentityDataSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var scopedProvider = scope.ServiceProvider;

            var roleManager = scopedProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scopedProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var configuration = scopedProvider.GetRequiredService<IConfiguration>();
            var logger = scopedProvider.GetRequiredService<ILoggerFactory>().CreateLogger("IdentityDataSeeder");

            var roleNames = new[] { "Admin", "Manager", "Editor", "Viewer" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    var roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
                    if (!roleResult.Succeeded)
                    {
                        logger.LogError("Failed to create {Role} role: {Errors}", roleName, string.Join(", ", roleResult.Errors));
                        continue;
                    }
                    logger.LogInformation("Role {Role} created successfully", roleName);
                }
            }

            var adminSettings = configuration.GetSection("DefaultAdminUser");
            var email = adminSettings["Email"];
            var password = adminSettings["Password"];
            var fullName = adminSettings["FullName"] ?? "Administrator";
            var phone = adminSettings["Phone"] ?? "0000000000";

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                logger.LogWarning("Default admin user configuration missing. Skipping admin user seeding.");
                return;
            }

            var adminUser = await userManager.FindByEmailAsync(email);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FullName = fullName,
                    Phone = phone,
                    EmailConfirmed = true
                };

                var createResult = await userManager.CreateAsync(adminUser, password);
                if (!createResult.Succeeded)
                {
                    logger.LogError("Failed to create default admin user: {Errors}", string.Join(", ", createResult.Errors));
                    return;
                }
                logger.LogInformation("Default admin user {Email} created successfully", email);
            }

            if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
            {
                var addToRoleResult = await userManager.AddToRoleAsync(adminUser, "Admin");
                if (!addToRoleResult.Succeeded)
                {
                    logger.LogError("Failed to add user {Email} to role {Role}: {Errors}", adminUser.Email, "Admin", string.Join(", ", addToRoleResult.Errors));
                }
                else
                {
                    logger.LogInformation("User {Email} added to role {Role}", adminUser.Email, "Admin");
                }
            }
        }
    }
}

