
using GymManagmentSystem.DAL.Context;
using GymManagmentSystem.DAL.Models;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace GymManagmentSystem.DAL.Date.DataSeed;

public static class PlanDataSeeding
{
    public static async Task SeedAsync(GymDbContext dbContext,string SeedFolderPath,ILogger logger)
    {
        try
        {
            if(!dbContext.Plans.Any())
            {
                var Plans = LoadDataFromFileJson<Plan>(SeedFolderPath, "Plans.json");
                if (Plans.Any())
                {
                    dbContext.Plans.AddRange(Plans);
                    logger.LogInformation($"Plans Seeded With Count = {Plans.Count}");
                }
                if (dbContext.ChangeTracker.HasChanges())
                   await dbContext.SaveChangesAsync();
                else
                    logger.LogInformation($"Plans Seeded Already"); 

            }

        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Plan Data Seed Failed");
            throw;
        }

    }
    private static List<T> LoadDataFromFileJson<T>(string FolderPath,string FileName)
    {
        var FilePath = Path.Combine(FolderPath, FileName);
        if (!File.Exists(FilePath))
        {
            throw new FileNotFoundException($"Seed Data File Not Found {FilePath}");
        }
        var Data = File.ReadAllText(FilePath);
        var ReturnedData = JsonSerializer.Deserialize<List<T>>(Data, new JsonSerializerOptions()
        {
            PropertyNameCaseInsensitive = true,
        });
        return ReturnedData ?? [];
    }
}
