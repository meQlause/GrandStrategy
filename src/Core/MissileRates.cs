using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Core
{
    public sealed class MissileRates
    {
        public MissileRates(double fireRate, double reachScale, Amounts damage)
        {
            FireRate = fireRate;
            ReachScale = reachScale;
            Damage = damage;
        }

        public double FireRate { get; }

        public double ReachScale { get; }

        public Amounts Damage { get; }
    }
}
