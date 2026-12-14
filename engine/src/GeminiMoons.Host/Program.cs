using GeminiMoons.Core.Config;
using GeminiMoons.Core.Random;

var dir = Path.Combine(AppContext.BaseDirectory, "config");

var sim = ConfigLoader.Load<SimulationConfig>(Path.Combine(dir, "simulation.json"));
var phys = ConfigLoader.Load<PhysicsConfig>(Path.Combine(dir, "physics.json"));
var units = ConfigLoader.Load<Dictionary<string, UnitStats>>(Path.Combine(dir, "units.json"));

sim.Validate();

foreach (var unit in units.Values)
    unit.Validate();

var config = new GameConfig(sim, phys, units);

Console.WriteLine($"Seed: {config.Simulation.Seed}, unidades: {config.Units.Count}");

ulong matchSeed = Xoshiro256.DeriveMatchSeed(sim.Seed, sim.MaximumUnitCapacity);
var rng = new Xoshiro256(matchSeed);

Console.WriteLine($"RNG: {rng} MatchSeed: {matchSeed}");