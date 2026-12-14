using GeminiMoons.Core.Random;

namespace GeminiMoons.Core.Tests;

public class Xoshiro256Tests
{
    [Fact]
    public void SameSeed_SameSecuence()
    {
        var a = new Xoshiro256(12345);
        var b = new Xoshiro256(12345);

        for (int i = 0; i < 1000; i++)
            Assert.Equal(a.NextUInt64(), b.NextUInt64());
    }

    [Fact]
    public void DiffSeed_DiffSecuence()
    {
        var a = new Xoshiro256(1);
        var b = new Xoshiro256(2);

        Assert.NotEqual(a.NextUInt64(), b.NextUInt64());
    }

    [Fact]
    public void DeriveMatchSeed_IsDeterministic()
    {
        Assert.Equal(
            Xoshiro256.DeriveMatchSeed(47, 5000),
            Xoshiro256.DeriveMatchSeed(47, 5000));
    }

    [Fact]
    public void DeriveMatchSeed_ChangeByUnitNumber()
    {
        Assert.NotEqual(
            Xoshiro256.DeriveMatchSeed(47, 100),
            Xoshiro256.DeriveMatchSeed(47, 101));
    }

    [Fact]
    public void NextDouble_ThisIsInUnitRange()
    {
        var rng = new Xoshiro256(7);

        for (int i = 0; i < 10000; i++)
        {
            double d = rng.NextDouble();
            Assert.True(d >= 0.0 && d < 1.0);
        }
    }
}