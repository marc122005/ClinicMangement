using ClinicMangementSystem.Contexts;
using ClinicMangementSystem.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace ClinicMangementSystem
{
    public static class ProgramExtensions
    {
        public static async Task<WebApplication> MigrateAndSeedDatabase(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            
            var services = scope.ServiceProvider;
            var context = services.GetRequiredService<ClinicDBContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<ClinicDBContext>>();

            var pendings = (await context.Database.GetPendingMigrationsAsync()).ToList();

            if(pendings.Any())
            {
                logger.LogInformation("Applying pending migrations: {Migrations}", string.Join(", ", pendings));
                await context.Database.MigrateAsync();
                logger.LogInformation("Migrations applied successfully.");
            }
            else
            {
                logger.LogInformation("No pending migrations found.");
            }



            var folderPath = Path.Combine(app.Environment.ContentRootPath, "DataSeeding" , "Files");
            
            await ClinicDataSeeder.SeedAsync(context, folderPath, logger, CancellationToken.None);

            return app;
        }
    }
}
