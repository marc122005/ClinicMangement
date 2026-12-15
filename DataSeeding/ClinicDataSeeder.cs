using ClinicMangementSystem.Contexts;
using ClinicMangementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace ClinicMangementSystem.DataSeeding
{
    public static class ClinicDataSeeder
    {
        public static async Task SeedAsync(ClinicDBContext context, string folderPath, ILogger logger, CancellationToken cancellationToken)
        {
            try
            {
                if (!await EntityFrameworkQueryableExtensions.AnyAsync<Clinic>(
                context.Clinics,
                cancellationToken))
                {
                    var clinics = LoadFromJson<Clinic>(folderPath, "clinics.json");
                    foreach (var clinic in clinics)
                    {
                        logger.LogInformation(
                            "Clinic: {Name} | Phone: {Phone}",
                            clinic.Name,
                            clinic.Phone
                        );
                    }
                    context.Clinics.AddRange(clinics);

                    if (context.ChangeTracker.HasChanges())
                    {
                        await context.SaveChangesAsync(cancellationToken);
                        logger.LogInformation("Seeded clinics data successfully.");
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while seeding clinics data.");
                throw;

            }
        }
        private static List<T> LoadFromJson<T>(string folderPath, string fileName)
        {
            var filePath = Path.Combine(folderPath, fileName);

            if (!File.Exists(filePath))
                throw new FileNotFoundException(filePath);

            var jsonData = File.ReadAllText(filePath);

            // Print actual file path
            Console.WriteLine($"FILE PATH: {filePath}");

            // Print actual JSON content
            Console.WriteLine($"JSON CONTENT: {jsonData}");

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var result = JsonSerializer.Deserialize<List<T>>(jsonData, options);

            return result ?? [];
        }

    }
}
