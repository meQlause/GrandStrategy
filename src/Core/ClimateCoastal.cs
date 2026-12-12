using System;
using Targets = System.Collections.Generic.IReadOnlyCollection<string>;

namespace GS.Core
{
    public sealed class ClimateCoastal
    {
        private static readonly string[] EmptyTargets = Array.Empty<string>();

        public ClimateCoastal(double perDegree, double rate, double penaltyPerMeter, double minFactor)
        {
            SeaLevelPerDegree = perDegree;
            SeaLevelRate = rate;
            PenaltyPerMeter = penaltyPerMeter;
            MinFactor = minFactor;
        }

        public static ClimateCoastal None { get; } = new ClimateCoastal(0.0, 0.0, 0.0, 1.0);

        public double SeaLevelPerDegree { get; }

        public double SeaLevelRate { get; }

        public double PenaltyPerMeter { get; }

        public double MinFactor { get; }

        public Targets Targets { get; private set; } = EmptyTargets;

        public double DamageThreshold { get; private set; }

        public double LandDamagePerMeter { get; private set; }

        public ClimateCoastal WithTargets(Targets targets, double damageThreshold, double landDamagePerMeter)
        {
            return new ClimateCoastal(SeaLevelPerDegree, SeaLevelRate, PenaltyPerMeter, MinFactor)
            {
                Targets = targets ?? EmptyTargets,
                DamageThreshold = damageThreshold,
                LandDamagePerMeter = landDamagePerMeter,
            };
        }

        public double NextSeaLevel(double currentMeters, double temperatureDelta)
        {
            double target = Math.Max(0.0, temperatureDelta) * SeaLevelPerDegree;
            return currentMeters + ((target - currentMeters) * SeaLevelRate);
        }

        public double Factor(double seaLevelMeters, double coastalShare)
        {
            if (seaLevelMeters <= 0.0 || coastalShare <= 0.0 || PenaltyPerMeter <= 0.0)
            {
                return 1.0;
            }

            return Math.Max(MinFactor, 1.0 - (seaLevelMeters * coastalShare * PenaltyPerMeter));
        }

        public double DamageRate(double seaLevelMeters)
        {
            if (LandDamagePerMeter <= 0.0 || seaLevelMeters <= DamageThreshold)
            {
                return 0.0;
            }

            return (seaLevelMeters - DamageThreshold) * LandDamagePerMeter;
        }
    }
}
