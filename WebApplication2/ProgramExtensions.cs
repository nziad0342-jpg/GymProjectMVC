using Microsoft.EntityFrameworkCore;
using WebApplication2.Contexts;
using WebApplication2.Data_Seeding;


namespace WebApplication2
{
    public static class ProgramExtensions
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app)
        {
          using  var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var pendingMigrations = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();
            if(pendingMigrations.Count > 0)
            {
                logger.LogInformation($"Applying{pendingMigrations.Count} Pending Migrations");
                await dbContext.Database.MigrateAsync();
            }

            var seedPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");
            await GymDataSeeding.SeedAsyn(dbContext, seedPath, logger);
        }
    }

   
}
