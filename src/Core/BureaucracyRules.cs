using System;
using System.Collections.Generic;
using System.Linq;
using Levels = System.Collections.Generic.IReadOnlyList<GS.Core.BureaucracyLevel>;

namespace GS.Core
{
    public sealed class BureaucracyRules
    {
        private static readonly BureaucracyLevel ZeroLevel = new BureaucracyLevel(0.0, 0.0, 0.0);
        private readonly double _maxRateBonus;

        public BureaucracyRules(Levels levels, BureaucracyCrowd crowd)
        {
            Levels = levels ?? throw new ArgumentNullException(nameof(levels));
            Crowd = crowd ?? throw new ArgumentNullException(nameof(crowd));
            _maxRateBonus = Levels.Count > 0 ? Levels.Max(level => level.CapitalRateBonus) : 0.0;
        }

        public static BureaucracyRules None { get; } =
            new BureaucracyRules(new List<BureaucracyLevel>(), BureaucracyCrowd.None);

        public bool IsActive => Levels.Count > 0;

        public Levels Levels { get; }

        public BureaucracyCrowd Crowd { get; }

        public BureaucracyLevel LevelAt(int step)
        {
            if (!IsActive)
            {
                return ZeroLevel;
            }

            int clamped = Math.Max(0, Math.Min(Levels.Count - 1, step));
            return Levels[clamped];
        }

        public double MaintenanceShare(int step) => LevelAt(step).MaintenanceShare;

        public double TaxEfficiency(int step) => LevelAt(step).TaxEfficiency;

        public double CapitalRateScale(int step) => 1.0 + LevelAt(step).CapitalRateBonus;

        public double CapitalCapBonus(int step) => LevelAt(step).CapitalCapBonus;

        public double ResearchFactor(int step)
        {
            double raw = 1.0 - (LevelAt(step).StaffShare * Crowd.ResearchCrowdOut);
            return IsActive ? Math.Max(Crowd.MinResearchFactor, raw) : 1.0;
        }

        public double EconomyFactor(int step)
        {
            double raw = 1.0 - (LevelAt(step).StaffShare * Crowd.EconomyCrowdOut);
            return IsActive ? Math.Max(0.0, raw) : 1.0;
        }

        public double CapacityLevel(int step)
        {
            return _maxRateBonus > 0.0 ? LevelAt(step).CapitalRateBonus / _maxRateBonus : 0.0;
        }
    }
}
