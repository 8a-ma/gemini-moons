namespace GeminiMoons.Core.Config;

public sealed record UnitStats(
    int Attack,
    int Defence,
    int Health,
    int MaxVelocity,
    int Acceleration 
)
{
    public void Validate()
    {
        if (Health <= 0)
            throw new InvalidDataException("health must be greater than 0.");
        
        if (MaxVelocity <= 0 || Acceleration <= 0)
            throw new InvalidDataException("max_velocity and acceleartion they cannot be negative.");
    }
};