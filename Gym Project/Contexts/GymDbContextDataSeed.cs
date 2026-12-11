using Gym_Project.Entities;
using System.Text.Json;

namespace Gym_Project.Contexts
{
    public static class GymDbContextDataSeed
    {
        public static async Task SeedAsync(GymDbContext dbContext, CancellationToken ct =default)
        {
            if (!dbContext.plans.Any())
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", "Plans.json");

                if (File.Exists(filePath))
                {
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
            }
        }
    }
}