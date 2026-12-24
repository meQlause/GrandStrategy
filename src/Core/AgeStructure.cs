using System;

namespace GS.Core
{
    public sealed class AgeStructure
    {
        public AgeStructure(double young, double working, double elderly)
        {
            Normalize(young, working, elderly);
        }

        public static AgeStructure Default { get; } = new AgeStructure(0.25, 0.60, 0.15);

        public double Young { get; private set; }

        public double Working { get; private set; }

        public double Elderly { get; private set; }

        public double Room { get; private set; } = 1.0;

        public double Senior { get; private set; }

        public AgeStructure Clone()
        {
            return new AgeStructure(Young, Working, Elderly) { Room = Room, Senior = Senior };
        }

        public double CrudeDeath(double deathRate, AgeRules rules)
        {
            AgeRules checkedRules = rules ?? throw new ArgumentNullException(nameof(rules));
            if (!checkedRules.HasDeathsByAge)
            {
                return deathRate;
            }

            double younger = (Young + Working) * checkedRules.YoungerDeathMultiplier;
            return deathRate * (younger + (Elderly * checkedRules.ElderlyDeathMultiplier));
        }

        public void Resettle(double before, double after)
        {
            Room = before > 0.0 && after > 0.0 ? Math.Max(1.0, Room * before / after) : Room;
        }

        public void Step(double birthRate, double deathRate, double yearFraction, AgeRules rules)
        {
            AgeRules checkedRules = rules ?? throw new ArgumentNullException(nameof(rules));
            if (!checkedRules.IsActive || yearFraction <= 0.0)
            {
                return;
            }

            double younger = checkedRules.HasDeathsByAge ? deathRate * checkedRules.YoungerDeathMultiplier : deathRate;
            double growth = birthRate - CrudeDeath(deathRate, checkedRules);
            Room = checkedRules.Homes.NextRoom(Room, growth, yearFraction);
            double youthOut = Math.Min(Young, (Young / checkedRules.YouthYears) * yearFraction);
            double workOut = Retire(checkedRules, younger, yearFraction);
            double youngDead = Math.Min(Young - youthOut, Young * younger * yearFraction);
            double workDead = Math.Min(Working - workOut, Working * younger * yearFraction);
            double elderlyRate = deathRate * checkedRules.ElderlyDeathMultiplier;
            double elderlyDead = Math.Min(Elderly, Elderly * elderlyRate * yearFraction);
            double nextYoung = Math.Max(0.0, Young + (birthRate * yearFraction) - youthOut - youngDead);
            double nextWorking = Math.Max(0.0, Working + youthOut - workOut - workDead);
            double nextElderly = Math.Max(0.0, Elderly + workOut - elderlyDead);
            Normalize(nextYoung, nextWorking, nextElderly);
        }

        public double FertilityScale(AgeRules rules)
        {
            AgeRules checkedRules = rules ?? throw new ArgumentNullException(nameof(rules));
            if (!checkedRules.IsActive || checkedRules.ReferenceWorking <= 0.0)
            {
                return 1.0;
            }

            double share = Math.Clamp(Working / checkedRules.ReferenceWorking, checkedRules.MinFertilityScale, 1.2);
            return share * checkedRules.Homes.BirthFactor(Room);
        }

        public double LaborScale(AgeRules rules)
        {
            AgeRules checkedRules = rules ?? throw new ArgumentNullException(nameof(rules));
            if (!checkedRules.IsActive || checkedRules.ReferenceWorking <= 0.0)
            {
                return 1.0;
            }

            double ratio = Math.Max(0.01, Working / checkedRules.ReferenceWorking);
            return Math.Pow(ratio, checkedRules.LaborElasticity);
        }

        public double AgingCostFactor(AgeRules rules, double welfareLevel, double healthLevel)
        {
            AgeRules checkedRules = rules ?? throw new ArgumentNullException(nameof(rules));
            if (!checkedRules.IsActive)
            {
                return 0.0;
            }

            double excess = Math.Max(0.0, Elderly - checkedRules.DefaultShares.Elderly);
            double pension = checkedRules.PensionPerElderlyOutput * (1.0 + Math.Max(0.0, welfareLevel));
            double health = checkedRules.HealthAgingScale * (1.0 + Math.Max(0.0, healthLevel));
            return excess * (pension + health);
        }

        private double Retire(AgeRules rules, double deathRate, double years)
        {
            SeniorRules seniors = rules.Seniors;
            if (!seniors.IsActive)
            {
                return Math.Min(Working, (Working / rules.WorkingYears) * years);
            }

            Senior = Senior > 0.0 ? Math.Min(Senior, Working) : Working * seniors.StartShare(Young);
            double retired = Math.Min(Senior, (Senior / seniors.Years) * years);
            double promoted = (Working - Senior) / (rules.WorkingYears - seniors.Years) * years;
            Senior = Math.Max(0.0, Senior + promoted - retired - (Senior * deathRate * years));
            return retired;
        }

        private void Normalize(double young, double working, double elderly)
        {
            double clampedYoung = Math.Max(0.0, young);
            double clampedWorking = Math.Max(0.0, working);
            double clampedElderly = Math.Max(0.0, elderly);
            double total = clampedYoung + clampedWorking + clampedElderly;
            if (total <= 0.0)
            {
                Young = 0.25;
                Working = 0.60;
                Elderly = 0.15;
                return;
            }

            Young = clampedYoung / total;
            Working = clampedWorking / total;
            Elderly = clampedElderly / total;
            Senior /= total;
        }
    }
}
