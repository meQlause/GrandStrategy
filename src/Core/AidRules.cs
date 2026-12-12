namespace GS.Core
{
    public sealed class AidRules
    {
        public AidRules(double minDamage, double cost, AidPackage package, AidImpact impact)
        {
            MinDamage = minDamage;
            Cost = cost;
            Package = package;
            Impact = impact;
        }

        public static AidRules None { get; } = new AidRules(0.0, 0.0, AidPackage.None, AidImpact.None);

        public bool IsActive => Package.Money > 0.0 || Package.Goods > 0.0 || Impact.Boost > 0.0;

        public double MinDamage { get; }

        public double Cost { get; }

        public AidPackage Package { get; }

        public AidImpact Impact { get; }

        public int MaxTargets { get; private set; } = 6;

        public AidRules WithMaxTargets(int maxTargets)
        {
            return new AidRules(MinDamage, Cost, Package, Impact) { MaxTargets = maxTargets };
        }
    }
}
