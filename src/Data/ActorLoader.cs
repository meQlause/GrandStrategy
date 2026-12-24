using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class ActorLoader
    {
        private static readonly string[] BaseMetrics =
        {
            SocietyKeys.Stability,
            SocietyKeys.LivingStandard,
            ActorKeys.DebtToOutput,
            ActorKeys.Trust,
            ActorKeys.Relation,
            ActorKeys.Territory,
            ActorKeys.Hostility,
            ActorKeys.DefenseAid,
            ActorKeys.Research,
            ActorKeys.Military,
            ActorKeys.SanctionLeverage,
            GovernanceKeys.CapacityMetric,
            ClimateKeys.CleanMetric,
            ActorKeys.AllianceSecurity,
        };

        public static ISet<string> Metrics(ForecastRules forecast)
        {
            return new HashSet<string>(BaseMetrics.Concat(forecast.Assets.Select(asset => asset.StockId)));
        }

        public static ActorRules Load(JToken root, FinanceReferences references, IEnumerable<string> categoryIds)
        {
            ForecastRules forecast = LoadForecast(root, references.StockIds);
            PolicyRules policy = PolicyRulesLoader.Load(root, Targets(references, categoryIds));
            double longest = Math.Max(policy.DelayMonths.Democratic, policy.DelayMonths.Authoritarian);
            int shortest = Math.Min(forecast.HorizonYears, forecast.Scale.Coarse.HorizonYears);
            if (longest >= shortest * TickScheduler.MonthsPerYear)
            {
                throw new InvalidDataException("actors forecast horizon must exceed the longest policy delay");
            }

            ScoringRules scoring = ScoringLoader.Load(root, forecast);
            CapitalRules capital = LoadCapital(root);
            CheckAffordable(policy, capital);
            LeaderRules leaders = LeaderLoader.Load(root, references.RecipeIds, Metrics(forecast));
            BureaucracyRules bureaucracy = BureaucracyLoader.Load(root, references.RecipeIds);
            CheckBureaucracy(policy, bureaucracy);
            return new ActorRules(policy, scoring, capital, leaders).WithBureaucracy(bureaucracy);
        }

        private static HashSet<string> Targets(FinanceReferences references, IEnumerable<string> categoryIds)
        {
            var targets = new HashSet<string>(categoryIds.Select(id => FiscalPolicy.BudgetPrefix + id))
            {
                FiscalPolicy.IncomeTax,
                FiscalPolicy.ConsumptionTax,
                FiscalPolicy.CorporateTax,
                MigrationKeys.Immigration,
                MilitaryKeys.Mobilization,
                MilitaryKeys.Quality,
                ResearchKeys.Budget,
                GovernanceKeys.Bureaucracy,
                GovernanceKeys.CivilLiberty,
                ClimateKeys.CarbonTax,
                AiKeys.ProgramLever,
                AiKeys.UbiLever,
                FinanceKeys.QualityStandard,
            };
            foreach (string stockId in references.Tradable)
            {
                targets.Add(TradeKeys.Tariff + stockId);
                targets.Add(TradeKeys.Reserve + stockId);
                targets.Add(TradeKeys.Ban + stockId);
            }

            targets.UnionWith(references.CountryIds.Select(id => TradeKeys.Sanction + id));
            return targets;
        }

        private static void CheckBureaucracy(PolicyRules policy, BureaucracyRules bureaucracy)
        {
            PolicyLever? lever = policy.Levers.FirstOrDefault(item => item.Target == GovernanceKeys.Bureaucracy);
            if (bureaucracy.IsActive && (lever == null || lever.Range.Levels.Count != bureaucracy.Levels.Count))
            {
                throw new InvalidDataException("bureaucracy lever needs one level per bureaucracy level");
            }
        }

        private static void CheckAffordable(PolicyRules policy, CapitalRules capital)
        {
            double cheapestScale = Math.Min(policy.CostScale.Democratic, policy.CostScale.Authoritarian);
            IEnumerable<double> costs = policy.Levers.Select(lever => lever.Terms.Cost);
            double dearest = costs.Concat(policy.Options.Select(option => option.Cost)).DefaultIfEmpty(0.0).Max();
            if (dearest * cheapestScale > capital.Cap)
            {
                throw new InvalidDataException("an action costs more political capital than the cap allows");
            }
        }

        private static ForecastRules LoadForecast(JToken root, ISet<string> stockIds)
        {
            JToken section = root["forecast"] ?? throw new InvalidDataException("actors.json needs 'forecast'");
            int interval = ContentCheck.Count(section, "intervalYears", "forecast");
            int horizon = ContentCheck.Count(section, "horizonYears", "forecast");
            ScaleRules scale = LoadScale(section, horizon);
            var forecast = new ForecastRules(interval, horizon, LoadAssets(section, stockIds), scale);
            if (section["researchHalf"] != null)
            {
                forecast = forecast.WithResearchHalf(ContentCheck.Positive(section, "researchHalf", "forecast"));
            }

            if (section["militaryHalf"] != null)
            {
                forecast = forecast.WithMilitaryHalf(ContentCheck.Positive(section, "militaryHalf", "forecast"));
            }

            if (section["sanctionHalf"] != null)
            {
                forecast = forecast.WithSanctionHalf(ContentCheck.Positive(section, "sanctionHalf", "forecast"));
            }

            return ActorForecastLoader.LoadDebtScale(section, forecast);
        }

        private static ScaleRules LoadScale(JToken forecast, int horizon)
        {
            JToken section = forecast["scale"] ?? throw new InvalidDataException("forecast needs 'scale'");
            int trade = ContentCheck.Count(section, "activeTrade", "forecast scale");
            int candidates = ContentCheck.Count(section, "maxCandidates", "forecast scale");
            int budget = ContentCheck.Count(section, "turnBudget", "forecast scale");
            double share = ContentCheck.Fraction(section, "coarseShare", "forecast scale");
            int coarseHorizon = ContentCheck.Count(section, "coarseHorizonYears", "forecast scale");
            int coarseInterval = ContentCheck.Count(section, "coarseIntervalYears", "forecast scale");
            if (coarseHorizon > horizon)
            {
                throw new InvalidDataException("coarse forecast horizon cannot exceed the full horizon");
            }

            var coarse = new CoarseRules(share, coarseHorizon, coarseInterval);
            var scale = new ScaleRules(trade, new ThinkRules(candidates, budget), coarse, LoadHistory(section));
            return section["activeCoastal"] == null
                ? scale
                : scale.WithActiveCoastal(ContentCheck.Count(section, "activeCoastal", "forecast scale"));
        }

        private static HistoryRules LoadHistory(JToken scale)
        {
            JToken section = scale["history"] ?? throw new InvalidDataException("forecast scale needs 'history'");
            int recent = ContentCheck.Count(section, "recentWeeks", "history");
            int months = ContentCheck.Count(section, "recentMonths", "history");
            int bucket = ContentCheck.Count(section, "bucketWeeks", "history");
            int years = ContentCheck.Count(section, "bucketYears", "history");
            int decades = ContentCheck.Count(section, "kronikDecades", "history");
            if (recent < bucket || TickScheduler.WeeksPerYear % bucket != 0)
            {
                throw new InvalidDataException("history buckets must divide a year and fit the recent window");
            }

            return new HistoryRules(recent, bucket, years, decades).WithRecentMonths(months);
        }

        private static List<AssetValue> LoadAssets(JToken section, ISet<string> stockIds)
        {
            var assets = new List<AssetValue>();
            var seen = new HashSet<string>();
            foreach (JToken item in ContentCheck.Items(section, "assets"))
            {
                string stockId = ContentCheck.Text(item, "stock", "forecast asset");
                ContentCheck.Known(stockIds, stockId, "forecast asset");
                ContentCheck.Unique(seen, stockId, "forecast asset");
                double weight = ContentCheck.Positive(item, "weight", "forecast asset '" + stockId + "'");
                assets.Add(new AssetValue(stockId, weight, ContentCheck.Positive(item, "half", stockId)));
            }

            return assets;
        }

        private static CapitalRules LoadCapital(JToken root)
        {
            JToken section = root["capital"] ?? throw new InvalidDataException("actors.json needs 'capital'");
            double initial = ContentCheck.Number(section, "initial", "capital");
            double cap = ContentCheck.Positive(section, "cap", "capital");
            double rate = ContentCheck.Positive(section, "rate", "capital");
            double floor = ContentCheck.Fraction(section, "floor", "capital");
            if (floor >= 1.0 || initial < 0.0 || initial > cap)
            {
                throw new InvalidDataException("capital needs floor below 1 and initial within 0..cap");
            }

            return new CapitalRules(initial, cap, rate, floor);
        }
    }
}
