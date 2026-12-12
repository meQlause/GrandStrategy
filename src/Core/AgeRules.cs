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

        public AgeRules WithLabor(double referenceWorking, double laborElasticity, double minFertility)
        {
            return new AgeRules(YouthYears, WorkingYears, ElderlyDeathMultiplier, DefaultShares)
            {
                ReferenceWorking = referenceWorking,
                LaborElasticity = laborElasticity,
                MinFertilityScale = minFertility,
                PensionPerElderlyOutput = PensionPerElderlyOutput,
                HealthAgingScale = HealthAgingScale,
            };
        }

        public AgeRules WithBurden(double pensionPerElderly, double healthAgingScale)
        {
            return new AgeRules(YouthYears, WorkingYears, ElderlyDeathMultiplier, DefaultShares)
            {
                ReferenceWorking = ReferenceWorking,
                LaborElasticity = LaborElasticity,
                MinFertilityScale = MinFertilityScale,
                PensionPerElderlyOutput = pensionPerElderly,
                HealthAgingScale = healthAgingScale,
            };
        }
    }
}
