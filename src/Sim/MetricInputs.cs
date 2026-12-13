using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Economy;
using GS.Society;

namespace GS.Sim
{
    internal sealed class MetricInputs
    {
        public MetricInputs(ModelSet models, string countryId, bool isNow)
        {
            ForecastRules forecast = models.Content.World.Politics.Actors.Scoring.Forecast;
            Society = isNow ? models.Society.ReadNow(countryId) : models.Society.Read(countryId);
            Finance = isNow ? models.Finance.ReadNow(countryId) : models.Finance.Read(countryId);
            Relation = models.Trade.Relations.Reciprocity(countryId);
            Hostility = models.Trade.Relations.Hostility(countryId);
            Territory = models.War.Territory(countryId);
            DefenseAid = models.War.DefenseAid(countryId);
            ResearchProgress = models.Research?.Progress(countryId) ?? 0.0;
            ResearchKnowledge = models.Research?.Knowledge(countryId) ?? 0.0;
            ResearchHalf = forecast.ResearchHalf;
            StandardHalf = models.Content.World.Politics.Society.Rules.Tuning.Curve.StandardHalf;
            int step = models.Finance.Policy(countryId).Steps.GetValueOrDefault(GovernanceKeys.Bureaucracy);
            BureaucracyCapacity = models.Content.World.Politics.Actors.Bureaucracy.CapacityLevel(step);
            MilitaryStrength = models.War.Read(countryId).Strength;
            MilitaryHalf = forecast.MilitaryHalf;
            PopulationStockId = models.Content.World.Population.PopulationStockId;
            TroopsStockId = models.War.Rules.Stocks.TroopsId;
            SanctionLeverage = ReadSanctions(models, countryId, forecast.SanctionHalf);
            DebtRatioHalf = forecast.DebtRatioHalf;
            DebtOutputReference = forecast.DebtOutputReference;
            CleanEmission = ReadCleanEmission(models, countryId);
            AllianceSecurity = ReadAllianceSecurity(models, countryId);
        }

        public SocietyReading Society { get; }

        public FinanceReading Finance { get; }

        public double Relation { get; }

        public double Hostility { get; }

        public double Territory { get; }

        public double DefenseAid { get; }

        public double ResearchProgress { get; }

        public double ResearchKnowledge { get; }

        public double ResearchHalf { get; }

        public double StandardHalf { get; }

        public double BureaucracyCapacity { get; }

        public double MilitaryStrength { get; }

        public double MilitaryHalf { get; }

        public string PopulationStockId { get; }

        public string TroopsStockId { get; }

        public double SanctionLeverage { get; }

        public double DebtRatioHalf { get; }

        public double DebtOutputReference { get; }

        public double CleanEmission { get; }

        public double AllianceSecurity { get; }

        private static double ReadCleanEmission(ModelSet models, string countryId)
        {
            ClimateRules climate = models.Content.Climate;
            if (!climate.IsActive)
            {
                return 0.0;
            }

            int techTier = models.Research?.Tier(countryId, climate.CleanTechBranch) ?? 0;
            int taxStep = models.Finance.Policy(countryId).Steps.GetValueOrDefault(ClimateKeys.CarbonTax);
            double cut = climate.CleanCut(techTier, taxStep);
            return cut <= 0.0 ? 0.0 : cut * models.Climate.Exposure(models.ById[countryId], models);
        }

        private static double ReadSanctions(ModelSet models, string countryId, double half)
        {
            IReadOnlyDictionary<string, int> steps = models.Finance.Policy(countryId).Steps;
            int active = 0;
            foreach (KeyValuePair<string, int> item in steps)
            {
                if (item.Value <= 0 || !item.Key.StartsWith(TradeKeys.Sanction, StringComparison.Ordinal))
                {
                    continue;
                }

                string targetId = item.Key.Substring(TradeKeys.Sanction.Length);
                if (targetId != countryId && models.IsLive(targetId) && IsJustified(models, countryId, targetId))
                {
                    active++;
                }
            }

            return active > 0 ? active / (active + half) : 0.0;
        }

        private static bool IsJustified(ModelSet models, string actorId, string targetId)
        {
            WarBook book = models.War.Book;
            if (book.Fronts.Any(front => IsEnemyOrAggressor(front, actorId, targetId)))
            {
                return true;
            }

            if (models.War.StepOf(targetId, TradeKeys.Sanction + actorId) > 0)
            {
                return true;
            }

            RelationBook relations = models.Trade.Relations;
            return relations.Rules.Bands.Count > 1
                && relations.Get(actorId, targetId) < relations.Rules.Bands[1].Minimum;
        }

        private static bool IsEnemyOrAggressor(Front front, string actorId, string targetId)
        {
            return front.Involves(targetId) && (front.SideA == targetId || front.Involves(actorId));
        }

        private static double ReadAllianceSecurity(ModelSet models, string countryId)
        {
            DiplomacyStep diplomacy = models.Diplomacy;
            BalancingRules balancing = diplomacy.Rules.Balancing;
            if (!balancing.IsActive)
            {
                return 0.0;
            }

            double selfScore = diplomacy.ScoreOf(models, countryId);
            double leaderScore = models
                .Countries.Select(other => other.CountryId)
                .Where(id => id != countryId && models.IsLive(id))
                .Select(id => diplomacy.ScoreOf(models, id))
                .DefaultIfEmpty(0.0)
                .Max();

            double threat = BalancingMath.ThreatScore(balancing, leaderScore, selfScore);
            if (threat <= 0.0)
            {
                return 0.0;
            }

            double total = 0.0;
            foreach (string partnerId in DefensePartners(models, diplomacy.Book, countryId))
            {
                total += BalancingMath.AllianceSecurityGain(balancing, threat, diplomacy.ScoreOf(models, partnerId));
            }

            return Math.Clamp(total, 0.0, 1.0);
        }

        private static HashSet<string> DefensePartners(ModelSet models, DiplomacyBook book, string countryId)
        {
            var partners = new HashSet<string>(book.AlliesOf(countryId), StringComparer.Ordinal);
            foreach (Organization org in book.Organizations.ForCountry(countryId))
            {
                if (book.Organizations.Rules.TypeOf(org.TypeId)?.SharedDefense == true)
                {
                    partners.UnionWith(org.Members);
                }
            }

            partners.Remove(countryId);
            partners.RemoveWhere(id => !models.IsLive(id) || models.War.Book.FrontOf(countryId)?.Involves(id) == true);
            return partners;
        }
    }
}
