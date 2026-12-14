namespace GeminiMoons.Core.Config;

public sealed record UnitStats(
    double MassKg,
    int Armor,
    int FireRateShotsPerS,
    double MaxVelocityMPS,
    double BroadcastRangeM,
    double DetectionRangeM,
    double AccelerationMPS2
)
{
    public void Validate()
    {
        if (MassKg <= 0)
            throw new InvalidDataException("mass_kg must be greater than 0.");
        
        if (MaxVelocityMPS <= 0 || AccelerationMPS2 < 0)
            throw new InvalidDataException("max_velocity and acceleration they cannot be negative.");
    }
};