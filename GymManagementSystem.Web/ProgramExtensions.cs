using GymManagementSystem.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem
{
    public static class ProgramExtensions
    {
        public static async Task MigrateAndSeedDataAsync(this WebApplication app)
        {
            var scope = app.Services.CreateScope();
            var services = scope.ServiceProvider;
            var gymContext = services.GetRequiredService<GymDbContext>();
            var logger = services.GetRequiredService<ILogger<Program>>();
            var seedFilePath = app.Environment.ContentRootPath;
            var filePath = Path.Combine(seedFilePath, "wwwroot", "files");
            var pendingMigrations = gymContext.Database.GetPendingMigrations();
            if (pendingMigrations.Count() > 0)
            {
                logger.LogInformation("Applying pending migrations...");
                gymContext.Database.Migrate();
                logger.LogInformation("Migrations applied successfully.");
            }
            await GymDataSeeding.SeedDataAsync(gymContext, filePath, logger);
        }
    }
}