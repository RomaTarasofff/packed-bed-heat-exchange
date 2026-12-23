using System.Text.Json;
using HeatExchange.Models;

namespace HeatExchange.Services;

public sealed class CalculationStore(IWebHostEnvironment environment)
{
    private readonly string _directory = Path.Combine(environment.ContentRootPath, "App_Data", "calculations");
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<SavedCalculation> SaveAsync(string name, CalculationInput input, CancellationToken token)
    {
        Directory.CreateDirectory(_directory);
        var saved = new SavedCalculation(Guid.NewGuid(), name, DateTimeOffset.UtcNow, input);
        var path = GetPath(saved.Id);
        var temporaryPath = path + ".tmp";
        try
        {
            await using (var stream = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                await JsonSerializer.SerializeAsync(stream, saved, JsonOptions, token);
            }

            File.Move(temporaryPath, path);
            return saved;
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }

    public async Task<SavedCalculation?> FindAsync(Guid id, CancellationToken token)
    {
        var path = GetPath(id);
        if (!File.Exists(path))
        {
            return null;
        }

        await using var stream = File.OpenRead(path);
        return await JsonSerializer.DeserializeAsync<SavedCalculation>(stream, JsonOptions, token);
    }

    public async Task<IReadOnlyList<SavedCalculation>> ListAsync(CancellationToken token)
    {
        if (!Directory.Exists(_directory))
        {
            return [];
        }

        var variants = new List<SavedCalculation>();
        foreach (var path in Directory.EnumerateFiles(_directory, "*.json"))
        {
            if (Guid.TryParseExact(Path.GetFileNameWithoutExtension(path), "N", out var id)
                && await FindAsync(id, token) is { } variant)
            {
                variants.Add(variant);
            }
        }

        return variants.OrderByDescending(variant => variant.SavedAt).ToArray();
    }

    private string GetPath(Guid id) => Path.Combine(_directory, $"{id:N}.json");
}
