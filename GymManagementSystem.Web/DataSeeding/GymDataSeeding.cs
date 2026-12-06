using System.Text.Json;
using System.Text.Json.Serialization;
using GymManagementSystem.Data.Context;
using GymManagementSystem.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem
{
    public static class GymDataSeeding
    {
        public static async Task SeedDataAsync(GymDbContext gymContext, string seedFilePath, ILogger logger, CancellationToken ct = default)
        {
            try
            {
                if (!await gymContext.Plans.AnyAsync(ct))
                {
                    var plans = ReadSeedDataFromJson<Plan>("plans.json", seedFilePath);
                    if (plans != null && plans.Count > 0)
                    {
                        await gymContext.Plans.AddRangeAsync(plans, ct);
                    }
                }
                if (gymContext.ChangeTracker.HasChanges())
                {
                    await gymContext.SaveChangesAsync(ct);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while seeding data");
                Console.WriteLine($"An error occurred while seeding data: {ex.Message}");
                throw;
            }
        }

        private static List<T> ReadSeedDataFromJson<T>(string fileName, string seedFilePath)
        {
            var fullPath = Path.Combine(seedFilePath, fileName);
            if (!File.Exists(fullPath))
            {
                throw new FileNotFoundException($"Seed file not found at path: {fullPath}");
            }

            var jsonData = File.ReadAllText(fullPath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            options.Converters.Add(new JsonStringEnumConverter());
            return JsonSerializer.Deserialize<List<T>>(jsonData, options) ?? new List<T>();
        }
    }
}