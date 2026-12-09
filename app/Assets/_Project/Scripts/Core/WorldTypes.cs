using System;

namespace FarmingGame.Core
{
    public enum QualityTierId
    {
        MacDevBalanced = 0,
        MobileHigh = 1,
        PcUltra = 2
    }

    public enum PlayerControlMode
    {
        OnFoot = 0,
        DrivingTractor = 1
    }

    public enum FarmToolId
    {
        Hoe = 0,
        ShovelSluice = 1,
        SeedlingTray = 2,
        Weeder = 3,
        Sickle = 4
    }

    public enum SoilSurfaceState
    {
        DryFallow = 0,
        Stubble = 1,
        PlowedFurrows = 2
    }

    public enum RiceGrowthStage
    {
        None = 0,
        Seedling = 1,
        Tillering = 2,
        Heading = 3,
        RipeGolden = 4
    }

    public enum DayLightPhase
    {
        DawnMist = 0,
        MorningSun = 1,
        HighNoon = 2,
        GoldenAfternoon = 3,
        NightHeadlights = 4
    }

    [Serializable]
    public struct Vec3 : IEquatable<Vec3>
    {
        public float X;
        public float Y;
        public float Z;

        public Vec3(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public float HorizontalDistanceTo(Vec3 other)
        {
            float dx = X - other.X;
            float dz = Z - other.Z;
            return (float)Math.Sqrt(dx * dx + dz * dz);
        }

        public bool Equals(Vec3 other)
        {
            return Math.Abs(X - other.X) < 0.0001f &&
                   Math.Abs(Y - other.Y) < 0.0001f &&
                   Math.Abs(Z - other.Z) < 0.0001f;
        }

        public override bool Equals(object obj)
        {
            return obj is Vec3 other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y, Z);
        }
    }

    public readonly struct FarmActionOutcome
    {
        public bool Success { get; }
        public string Code { get; }
        public string MessageVi { get; }
        public int AffectedCells { get; }

        public FarmActionOutcome(bool success, string code, string messageVi, int affectedCells = 0)
        {
            Success = success;
            Code = code ?? string.Empty;
            MessageVi = messageVi ?? string.Empty;
            AffectedCells = affectedCells;
        }

        public static FarmActionOutcome Ok(string code, string messageVi, int affectedCells = 1)
        {
            return new FarmActionOutcome(true, code, messageVi, affectedCells);
        }

        public static FarmActionOutcome Fail(string code, string messageVi)
        {
            return new FarmActionOutcome(false, code, messageVi, 0);
        }
    }
}
