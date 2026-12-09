namespace GeminiMoons.Core.Config;

public sealed record SimulationConfig(
    double TickHz,
    int Seed,
    int MaximumUnitCapacity
)
{
    public void Validate()
    {
        if (TickHz <= 0)
            throw new InvalidDataException("tick_hz must be greater than 0.");
        
        if (MaximumUnitCapacity <= 0)
            throw new InvalidDataException("maximum_unit_capacity must be greater than 0.");
    }
};