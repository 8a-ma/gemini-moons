namespace GeminiMoons.Core.Config;

public sealed record PhysicsConfig(
    double UniversalGravitationalConstant,
    double CoefficientRestitution
);