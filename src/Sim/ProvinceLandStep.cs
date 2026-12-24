using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Data;
using GS.War;
using Lands = System.Collections.Generic.Dictionary<string, GS.Sim.ProvinceLandReading>;

namespace GS.Sim
{
    internal sealed class ProvinceLandStep
    {
        private readonly ProvinceLandRules _rules;
        private readonly Lands _lands = new Lands();

        public ProvinceLandStep(ProvinceLandRules rules)
        {
            _rules = rules;
        }

        public IReadOnlyList<ProvinceLandReading> Snapshot() => _lands.Values.Select(item => item.Copy()).ToList();

        public void CloseYear(IReadOnlyList<Country> live, ModelSet models)
        {
            if (!_rules.IsActive || models.Focus == null)
            {
                return;
            }

            foreach (Country country in live)
            {
                double people = country.Ledger.Get(models.Focus.Rules.Life.PopulationId);
                foreach (string provinceId in models.War.Map.OwnedBy(country.CountryId))
                {
                    Settle(provinceId, people, models);
                }
            }
        }

        internal static double Level(double income, ProvinceProfileValues profile, ProvinceLandRules rules)
        {
            double span = Math.Log(rules.IncomeHigh / rules.IncomeLow);
            double wealth = Clamp(Math.Log(Math.Max(income, 1e-9) / rules.IncomeLow) / span);
            return Clamp(
                (rules.IncomeWeight * wealth)
                    + (rules.EducationWeight * profile.Education)
                    + (rules.HealthWeight * profile.Health)
            );
        }

        internal static double Space(double people, double level, ProvinceLandRules rules)
        {
            double town = rules.TownShareLow + ((rules.TownShareHigh - rules.TownShareLow) * level);
            return people * town * (1.0 + (rules.SpaceGain * level * level));
        }

        internal static double Near(double current, double target, ProvinceLandRules rules)
        {
            double pace = target > current ? rules.GrowPace : rules.FadePace;
            return current + ((target - current) * pace);
        }

        private static double Clamp(double value) => Math.Min(1.0, Math.Max(0.0, value));

        private void Settle(string provinceId, double people, ModelSet models)
        {
            ProvinceProfileValues? profile = models.Focus!.Life.Integration.ProfileOf(provinceId);
            if (profile == null)
            {
                return;
            }

            double level = Level(Income(provinceId, models), profile, _rules);
            double space = Space(people * models.Focus.Life.Share(provinceId), level, _rules);
            double ruin = Clamp(models.War.Damage.Read(provinceId, _rules.RuinStock));
            if (!_lands.TryGetValue(provinceId, out ProvinceLandReading? land))
            {
                double start = StageTarget(provinceId, level, models);
                _lands[provinceId] = Started(provinceId, (level, space, ruin, start));
                _lands[provinceId].OwnerId = models.War.Map.Owner(provinceId);
                return;
            }

            bool isFrozen = models.War.Map.IsOccupied(provinceId);
            land.OwnerId = models.War.Map.Owner(provinceId);
            land.LastDevelopment = land.Development;
            land.LastFootprint = land.Footprint;
            land.LastRuin = land.Ruin;
            land.LastStage = land.Stage;
            land.Ruin = ruin;
            land.Development = Moved(land.Development, level, isFrozen);
            land.Footprint = Moved(land.Footprint, space * (1.0 - ruin), isFrozen);
            double stage = StageTarget(provinceId, land.Development, models);
            land.Stage = isFrozen && stage > land.Stage ? land.Stage : CityStage.Near(land.Stage, stage, _rules.Stage);
        }

        private double StageTarget(string provinceId, double level, ModelSet models)
        {
            string owner = models.War.Map.Owner(provinceId);
            double knowledge = models.Research?.Knowledge(owner) ?? 0.0;
            int tier = models.Research?.Tier(owner, _rules.Stage.BonusBranch) ?? 0;
            return CityStage.Target(knowledge, tier, level, _rules.Stage);
        }

        private double Moved(double current, double target, bool isFrozen) =>
            isFrozen && target > current ? current : Near(current, target, _rules);

        private static ProvinceLandReading Started(
            string provinceId,
            (double Level, double Space, double Ruin, double Stage) start
        )
        {
            return new ProvinceLandReading
            {
                ProvinceId = provinceId,
                Development = start.Level,
                LastDevelopment = start.Level,
                Footprint = start.Space,
                LastFootprint = start.Space,
                Ruin = start.Ruin,
                LastRuin = start.Ruin,
                Stage = start.Stage,
                LastStage = start.Stage,
            };
        }

        private static double Income(string provinceId, ModelSet models)
        {
            string home = models.War.Map.Home(provinceId);
            return models.Content.Growth.Income.GetValueOrDefault(home) * models.Growth.Level(provinceId);
        }
    }
}
