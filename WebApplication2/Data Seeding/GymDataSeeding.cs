using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;
using WebApplication2.Contexts;
using WebApplication2.Entities;

namespace WebApplication2.Data_Seeding
{
    public class GymDataSeeding
    {

        public static async Task SeedAsyn(GymDbContext dbContext, string seedFilesPath, ILogger logger, CancellationToken ct = default)
        {
            try
            {
                if (!await dbContext.Plans.AnyAsync(ct))
                {
                    var plans = LoadDataFromJsonFile<Plan>("plans.json", seedFilesPath);
                    if (plans.Count > 0)
                    {
                        dbContext.Plans.AddRange(plans);
                        logger.LogInformation($"Seedes {plans.Count} plans");
                    }
                }
                if (dbContext.ChangeTracker.HasChanges())
                    await dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Gym data Seeding Failed");
            }

        }
        private static List<T> LoadDataFromJsonFile<T>(string filename, string foldepath)
        {
            var filepath = Path.Combine(foldepath, filename);

            if (!File.Exists(filepath))
            {
                throw new FileNotFoundException($"Seed data file not found : {filepath}");

            }

            var data = File.ReadAllText(filepath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
            options.Converters.Add(new JsonStringEnumConverter());
            return JsonSerializer.Deserialize<List<T>>(data, options);
        }
    }
}
