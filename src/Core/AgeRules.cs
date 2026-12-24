using System;

namespace GS.Core
{
    public sealed class AgeRules
    {
        public AgeRules(double youthYears, double workingYears, double elderlyDeath, AgeStructure defaults)
        {
            YouthYears = youthYears;
            WorkingYears = workingYears;
            ElderlyDeathMultiplier = elderlyDeath;
            DefaultShares = defaults ?? throw new ArgumentNullException(nameof(defaults));
            ReferenceWorking = DefaultShares.Working;
        }

        public static AgeRules None { get; } = new AgeRules(0.0, 0.0, 1.0, AgeStructure.Default);

        public bool IsActive => YouthYears > 0.0 && WorkingYears > 0.0;

        public double YouthYears { get; }

        public double WorkingYears { get; }

        public double ElderlyDeathMultiplier { get; }

        public AgeStructure DefaultShares { get; }

        public double ReferenceWorking { get; private set; }

        public double LaborElasticity { get; private set; } = 1.0;

        public double MinFertilityScale { get; private set; } = 1.0;

        public double PensionPerElderlyOutput { get; private set; }

        public double HealthAgingScale { get; private set; }

        public double YoungerDeathMultiplier { get; private set; }

        public SeniorRules Seniors { get; private set; } = SeniorRules.None;

        public HomeRules Homes { get; private set; } = HomeRules.None;

        public bool HasDeathsByAge => IsActive && YoungerDeathMultiplier > 0.0;

        public AgeRules WithLabor(double referenceWorking, double laborElasticity, double minFertility)
        {
            AgeRules copy = Copy();
            copy.ReferenceWorking = referenceWorking;
            copy.LaborElasticity = laborElasticity;
            copy.MinFertilityScale = minFertility;
            return copy;
        }

        public AgeRules WithBurden(double pensionPerElderly, double healthAgingScale)
        {
            AgeRules copy = Copy();
            copy.PensionPerElderlyOutput = pensionPerElderly;
            copy.HealthAgingScale = healthAgingScale;
            return copy;
        }

        public AgeRules WithDeathsByAge(double youngerDeathMultiplier, SeniorRules seniors)
        {
            AgeRules copy = Copy();
            copy.Seniors = seniors ?? throw new ArgumentNullException(nameof(seniors));
            copy.YoungerDeathMultiplier = youngerDeathMultiplier;
            return copy;
        }

        public AgeRules WithHomes(HomeRules homes)
        {
            AgeRules copy = Copy();
            copy.Homes = homes ?? throw new ArgumentNullException(nameof(homes));
            return copy;
        }

        private AgeRules Copy() => (AgeRules)MemberwiseClone();
    }
}
