using Gym_Project.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Gym_Project.Contexts
{
    public static class GymDbContextDataSeed
    {
        public static async Task SeedAsync(GymDbContext dbContext, CancellationToken ct = default)
        {
            if (await dbContext.plans.AnyAsync(ct)) return;

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", "Plans.json");
            if (!File.Exists(filePath)) return;

            var jsonData = await File.ReadAllTextAsync(filePath, ct);
            var plans = JsonSerializer.Deserialize<List<Plan>>(jsonData, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (plans is not null && plans.Count > 0)
            {
                await dbContext.plans.AddRangeAsync(plans, ct);
                await dbContext.SaveChangesAsync(ct);
            }
        }

        public static async Task SeedIdentityAsync(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IConfiguration configuration)
        {
            string[] roles = ["SuperAdmin", "Admin"];
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    ThrowIfFailed(await roleManager.CreateAsync(new IdentityRole(role)), $"create role {role}");
            }

            // Passwords come from user-secrets, never from source code
            await EnsureUserAsync(
                userManager,
                userName: "GymAdmin",
                email: "karam.kerolos222@gmail.com",
                phone: "01000000000",
                firstName: "Kerolos",
                lastName: "Ashraf",
                password: configuration["SeedUsers:SuperAdminPassword"],
                role: "SuperAdmin");

            await EnsureUserAsync(
                userManager,
                userName: "FrontDesk",
                email: "desk@gym.com",
                phone: "01100000000",
                firstName: "Front",
                lastName: "Desk",
                password: configuration["SeedUsers:FrontDeskPassword"],
                role: "Admin");
        }

        private static async Task EnsureUserAsync(
            UserManager<ApplicationUser> userManager,
            string userName,
            string email,
            string phone,
            string firstName,
            string lastName,
            string? password,
            string role)
        {
            var user = await userManager.FindByEmailAsync(email)
                       ?? await userManager.FindByNameAsync(userName);

            if (user is null)
            {
                if (string.IsNullOrWhiteSpace(password))
                    throw new InvalidOperationException(
                        $"No seed password for {userName}. Add it to user-secrets under SeedUsers.");

                user = new ApplicationUser
                {
                    UserName = userName,
                    Email = email,
                    EmailConfirmed = true,
                    PhoneNumber = phone,
                    FirstName = firstName,
                    LastName = lastName
                };

                ThrowIfFailed(await userManager.CreateAsync(user, password), $"create user {userName}");
            }

            if (!await userManager.IsInRoleAsync(user, role))
                ThrowIfFailed(await userManager.AddToRoleAsync(user, role), $"add {userName} to {role}");
        }

        // Show the real reason instead of silently continuing without the account
        private static void ThrowIfFailed(IdentityResult result, string action)
        {
            if (!result.Succeeded)
                throw new InvalidOperationException(
                    $"Could not {action}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }
    }
}