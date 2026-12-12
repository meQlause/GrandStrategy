using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Core
{
    public sealed class BattleRules
    {
        public BattleRules(double killRate, double pressureRate, double captureAt, Amounts terrain)
        {
            KillRate = killRate;
            PressureRate = pressureRate;
            CaptureAt = captureAt;
            Terrain = terrain;
        }

        public double KillRate { get; }

        public double PressureRate { get; }

        public double CaptureAt { get; }

        public Amounts Terrain { get; }

        public double Defence(string terrain)
        {
            return Terrain.TryGetValue(terrain, out double bonus) ? bonus : 0.0;
        }
    }
}
