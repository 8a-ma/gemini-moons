using System.IO;
using GeminiMoons.Core.Config;

namespace GeminiMoons.Core.Tests;

public class ConfigLoaderTest
{
    private static T LoadFromJson<T>(string json)
    {
        var path = Path.GetTempFileName();

        try
        {
            File.WriteAllText(path, json);
            return ConfigLoader.Load<T>(path);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Load_SimulationJson_ReadValues()
    {
        var cfg = LoadFromJson<SimulationConfig>("""
            { "tick_ms": 33.3, "seed": 47, "maximum_unit_capacity": 5000 }
            """);
        
        Assert.Equal(47, cfg.Seed);
        Assert.Equal(5000, cfg.MaximumUnitCapacity);
    }

    [Fact]
    public void Validate_RejectNonPositiveTick()
    {
        var cfg = new SimulationConfig(TickHz: 0, Seed: 1, MaximumUnitCapacity: 10);

        Assert.Throws<InvalidDataException>(() => cfg.Validate());
    }
}