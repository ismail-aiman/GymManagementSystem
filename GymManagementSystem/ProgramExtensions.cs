using GymManagementSystem.Contexts;
using GymManagementSystem.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem
{
    public static class ProgramExtensions
    {
        public static async Task<WebApplication> MigrationAndSeedDataAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();

            if ((await dbContext.Database.GetPendingMigrationsAsync()).Any())
            {
                await dbContext.Database.MigrateAsync();
            } 


            var folderPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");

            await GymDataSeeding.SeedAsync(dbContext, folderPath);
            return app;
        }
    }
}
