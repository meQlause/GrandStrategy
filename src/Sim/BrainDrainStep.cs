using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Economy;
using GS.Research;
using GS.Society;
using Countries = System.Collections.Generic.IReadOnlyList<GS.Core.Country>;
using ScoreMap = System.Collections.Generic.Dictionary<string, double>;
using States = System.Collections.Generic.IReadOnlyDictionary<string, GS.Research.ResearchState>;

namespace GS.Sim
{
    internal sealed class BrainDrainStep
    {
        private readonly ResearchCatalog _catalog;
        private readonly ModelSet _models;
        private readonly BrainDrainRules _rules;

        private BrainDrainStep(ResearchCatalog catalog, ModelSet models)
        {
            _catalog = catalog;
            _models = models;
            _rules = catalog.Tuning.BrainDrain;
        }

        public static void Update(Countries live, States states, ResearchCatalog catalog, ModelSet models)
        {
            if (!catalog.Tuning.BrainDrain.IsActive || live.Count < 2)
            {
                return;
            }

            new BrainDrainStep(catalog, models).Apply(live, states);
        }

        private static double Average(ScoreMap scores)
        {
            double sum = 0.0;
            foreach (double value in scores.Values)
            {
                sum += value;
            }

            return scores.Count > 0 ? sum / scores.Count : 0.0;
        }

        private static void Distribute(States states, ScoreMap weights, double total)
        {
            double sum = 0.0;
            foreach (double value in weights.Values)
            {
                sum += value;
            }

            if (total <= 0.0 || sum <= 0.0)
            {
                return;
            }

            foreach (KeyValuePair<string, double> item in weights)
            {
                ResearchState state = states[item.Key];
                state.SetAbroad(state.Abroad + (total * item.Value / sum));
            }
        }

        private static double OpenFactor(string id, FinanceModel finance, PopulationRules population)
        {
            if (!finance.Knows(id) || !population.Migration.IsActive)
            {
                return 1.0;
            }

            int step = finance.Policy(id).Steps.GetValueOrDefault(MigrationKeys.Immigration, 1);
            MigrationLevel policy = population.Migration.Table.Level(step);
            return policy.Cap <= 0.0 ? 0.1 : 0.5 + (0.5 * policy.Selectivity) + Math.Min(1.0, policy.Cap * 10.0);
        }

        private void Apply(Countries live, States states)
        {
            ScoreMap scores = ComputeScores(live);
            double average = Average(scores);
            var pulls = new ScoreMap();
            double totalOut = 0.0;
            foreach (Country country in live)
            {
                totalOut += StepCountry(country, states[country.CountryId], scores[country.CountryId] - average, pulls);
            }

            Distribute(states, pulls, totalOut);
        }

        private double StepCountry(Country country, ResearchState state, double gap, ScoreMap pulls)
        {
            string id = country.CountryId;
            double decayed = state.Abroad * (1.0 - _rules.Decay);
            double baseline = country.Ledger.Get(_catalog.Links.EducatedStock) * _catalog.Tuning.People.ResearcherShare;
            if (gap < 0.0 && baseline > 0.0)
            {
                double maxLoss = baseline * _rules.MaxLossShare;
                double loss = Math.Min(maxLoss, baseline * _rules.Rate * (-gap));
                state.SetAbroad(Math.Max(-maxLoss, decayed - loss));
                return loss;
            }

            state.SetAbroad(decayed);
            if (gap > 0.0)
            {
                pulls[id] = gap * OpenFactor(id, _models.Finance, _models.Content.World.Population);
            }

            return 0.0;
        }

        private ScoreMap ComputeScores(Countries live)
        {
            var scores = new ScoreMap();
            int maxLevel = Math.Max(1, _catalog.Tuning.Levels.Count - 1);
            foreach (string id in live.Select(country => country.CountryId))
            {
                int step = _models.Finance.Knows(id)
                    ? _models
                        .Finance.Policy(id)
                        .Steps.GetValueOrDefault(ResearchKeys.Budget, _catalog.Links.BudgetLevel)
                    : _catalog.Links.BudgetLevel;
                double budget = (double)step / maxLevel;
                SocietyReading society = _models.Society.Read(id);
                double democratic = 1.0 - society.Direction;
                double score =
                    (budget * _rules.BudgetWeight)
                    + (society.Stability * _rules.StabilityWeight)
                    + (democratic * _rules.DirectionWeight);
                scores[id] = score;
            }

            return scores;
        }
    }
}
