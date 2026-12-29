using System.Text.Json;
using Gym.Context;
using Gym.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gym.SeedingData;

public static class GymSeedingPlan
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    public static async Task InitSeedingAsync(
        GymDbContext dbContext,
        string folderPath,
        CancellationToken cancellationToken = default)
    {
        await dbContext.Database.MigrateAsync(cancellationToken);

        var plans = await LoadDataFromJsonFileAsync<Plan>(
            "Plans.json",
            folderPath,
            cancellationToken);

        if (plans.Count == 0)
        {
            return;
        }

        // Plan.Id is an SQL Server IDENTITY column. Seed records must not be
        // inserted with explicit IDs, so use the natural key (Name) to make
        // this operation idempotent.
        var planNames = plans
            .Where(plan => !string.IsNullOrWhiteSpace(plan.Name))
            .Select(plan => plan.Name)
            .Distinct()
            .ToArray();

        var existingPlanNames = await dbContext.Plan
            .Where(plan => planNames.Contains(plan.Name))
            .Select(plan => plan.Name)
            .ToHashSetAsync(cancellationToken);

        var newPlans = plans
            .Where(plan => !string.IsNullOrWhiteSpace(plan.Name)
                && !existingPlanNames.Contains(plan.Name))
            .Select(plan =>
            {
                plan.Id = 0;
                return plan;
            })
            .ToList();

        if (newPlans.Count == 0)
        {
            return;
        }

        await dbContext.Plan.AddRangeAsync(newPlans, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public static async Task<List<T>> LoadDataFromJsonFileAsync<T>(
        string fileName,
        string folderPath,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new ArgumentException("A JSON file name is required.", nameof(fileName));
        }

        if (string.IsNullOrWhiteSpace(folderPath))
        {
            throw new ArgumentException("A JSON folder path is required.", nameof(folderPath));
        }

        var filePath = Path.IsPathRooted(fileName)
            ? fileName
            : Path.Combine(folderPath, fileName);

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"The seed data file was not found: {filePath}", filePath);
        }

        await using var stream = File.OpenRead(filePath);
        return await JsonSerializer.DeserializeAsync<List<T>>(stream, JsonOptions, cancellationToken)
            ?? [];
    }
}
