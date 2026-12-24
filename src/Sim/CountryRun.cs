using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;

namespace GS.Sim
{
    internal sealed class CountryRun
    {
        private readonly Country _country;
        private readonly ModelSet _models;
        private readonly PolicyDesk _desk;
        private readonly HarvestWeather _weather;
        private readonly PopulationStep _population;
        private int _lastNuclear = -1;
        private int _lastBureaucracy = -1;
        private int _lastCarbonTax = -1;

        public CountryRun(Country country, ModelSet models, PolicyDesk desk, HarvestWeather weather)
        {
            _country = country;
            _models = models;
            _desk = desk;
            _weather = weather;
            WarRules war = models.Content.World.Politics.War;
            _population = new PopulationStep(models.Content.World.Population, models.Finance, models.Society, war);
        }

        public string CountryId => _country.CountryId;

        public static void StepAll(IReadOnlyList<CountryRun> runs, ModelSet models, TickInfo? info)
        {
            foreach (CountryRun run in runs.Where(item => models.IsLive(item.CountryId)))
            {
                if (info != null)
                {
                    run.Advance(info);
                }
                else
                {
                    run.CloseYear();
                }
            }
        }

        public void Advance(TickInfo info)
        {
            if (info.Fires(TickTier.Yearly))
            {
                _weather.Apply(_country);
            }

            if (info.Fires(TickTier.Monthly))
            {
                AdvanceMonthly();
            }

            if (info.Fires(TickTier.Weekly))
            {
                _models.Runner.Run(TickTier.Weekly, _country, _population, _models.Focus);
            }

            if (info.Fires(TickTier.Monthly))
            {
                _models.Runner.Run(TickTier.Monthly, _country, _population, _models.Focus);
            }

            if (info.Fires(TickTier.Yearly))
            {
                _models.Runner.Run(TickTier.Yearly, _country, _population, _models.Focus);
            }
        }

        public void CloseYear()
        {
            IdentityStep.ApplyEthics(_country, _models);
            _models.Society.Step(_country, IdentityStep.SocietyContext(_country, _models, _desk.IsReformist));
            _models.Finance.CloseYear(_country);
        }

        private void AdvanceMonthly()
        {
            foreach (PolicyEdit edit in _desk.Advance())
            {
                ApplyEdit(edit, _country.CountryId);
            }

            GateNuclearProduction();
            ApplyBureaucracy();
            ApplyCarbonTax();
            CivilQualityStep.Apply(_country, _models);
            ProgramShift.Apply(_country, _models);
            AiStep.ApplyModifiers(_country, _models);
            AiStep.ApplyDecay(_country, _models.Content.AiRules);
            IdentityStep.ApplyEthics(_country, _models);
            _models.Diplomacy.ApplyMonthly(_country, _models.Finance.Rules.Money.FundsStockId);
        }

        private void ApplyEdit(PolicyEdit edit, string id)
        {
            if (edit.Changes.Count > 0)
            {
                _models.Finance.Adopt(id, _models.Finance.Policy(id).With(edit.Changes));
            }

            if (edit.War != null)
            {
                _models.War.Apply(edit.War, id, new List<ScoreTerm>());
            }

            if (edit.Relief != null)
            {
                _models.Finance.Relieve(id, edit.Relief);
            }

            if (edit.Integration != null)
            {
                _models.Focus?.Life.Integration.SetPolicy(edit.Integration.ProvinceId, edit.Integration.PolicyId);
            }

            if (edit.Diplomacy != null)
            {
                _models.Diplomacy.Apply(edit.Diplomacy, id, _models);
            }

            edit.Grant?.ApplyTo(_country);
        }

        private void GateNuclearProduction()
        {
            NuclearRules nuclear = _models.Content.World.Politics.War.Combat.Field.Nuclear;
            if (!nuclear.IsActive || _models.Research == null)
            {
                return;
            }

            int tier = _models.Research.Tier(_country.CountryId, nuclear.Delivery.BranchId);
            int gate = tier >= nuclear.Delivery.MinTier ? 1 : 0;
            if (gate == _lastNuclear)
            {
                return;
            }

            _lastNuclear = gate;
            _country.Modifiers.Put(MilitaryKeys.NuclearGateSource, nuclear.Delivery.StockId, gate, 0.0);
        }

        private void ApplyBureaucracy()
        {
            BureaucracyRules rules = _models.Content.World.Politics.Actors.Bureaucracy;
            if (!rules.IsActive)
            {
                return;
            }

            int step = _models.Finance.Policy(_country.CountryId).Steps.GetValueOrDefault(GovernanceKeys.Bureaucracy);
            if (step == _lastBureaucracy)
            {
                return;
            }

            _lastBureaucracy = step;
            _country.Modifiers.RemoveSource(GovernanceKeys.BureaucracySource);
            double factor = rules.EconomyFactor(step);
            if (factor >= 1.0)
            {
                return;
            }

            foreach (string target in rules.Crowd.EconomyTargets)
            {
                _country.Modifiers.Put(GovernanceKeys.BureaucracySource, target, factor, 0.0);
            }
        }

        private void ApplyCarbonTax()
        {
            CarbonTaxRules rules = _models.Content.Climate.CarbonTax;
            if (!rules.IsActive)
            {
                return;
            }

            int step = _models.Finance.Policy(_country.CountryId).Steps.GetValueOrDefault(ClimateKeys.CarbonTax);
            if (step == _lastCarbonTax)
            {
                return;
            }

            _lastCarbonTax = step;
            _country.Modifiers.RemoveSource(ClimateKeys.CarbonTaxSource);
            foreach (KeyValuePair<string, double> modifier in rules.Modifiers(step))
            {
                _country.Modifiers.Put(ClimateKeys.CarbonTaxSource, modifier.Key, modifier.Value, 0.0);
            }
        }
    }
}
