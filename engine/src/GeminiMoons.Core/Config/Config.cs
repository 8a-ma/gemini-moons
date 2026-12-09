namespace GeminiMoons.Core.Config;

public sealed record GameConfig(
    SimulationConfig Simulation,
    PhysicsConfig Physics,
    IReadOnlyDictionary<string , UnitStats> Units
);