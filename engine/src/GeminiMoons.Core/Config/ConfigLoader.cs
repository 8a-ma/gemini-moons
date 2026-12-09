// Config/ConfigLoader.cs
using System.Text.Json;

namespace GeminiMoons.Core.Config;

public static class ConfigLoader
{
    private static readonly JsonSerializerOptions ReadOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        ReadCommentHandling = JsonCommentHandling.Disallow,
        // UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
    };

    private static readonly JsonSerializerOptions WriteOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        WriteIndented = true,
    };

    public static T Load<T>(string path)
    {
        using var stream = File.OpenRead(path);
        return JsonSerializer.Deserialize<T>(stream, ReadOptions)
            ?? throw new InvalidDataException($"'{path}' is empty or null.");
    }

    public static void Save<T>(T value, string path)
    {
        using var stream = File.Create(path);
        JsonSerializer.Serialize(stream, value, WriteOptions);
    }
}