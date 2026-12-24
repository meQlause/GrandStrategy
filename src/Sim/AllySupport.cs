using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.War;
using AllyList = System.Collections.Generic.List<(GS.Core.Country Ally, double Strength)>;

namespace GS.Sim
{
    internal static class AllySupport
    {
        public static List<Country> DefendingAllies(WarField field, Front front)
        {
            DiplomacyStep? diplomacy = field.Diplomacy;
            if (diplomacy == null || !diplomacy.Rules.IsActive)
            {
                return new List<Country>();
            }

            return field
                .Countries.Keys.Where(id => IsEligibleDefenderAlly(field, front, diplomacy.Book, id))
                .OrderBy(item => item, StringComparer.Ordinal)
                .Select(id => field.Countries[id])
                .ToList();
        }

        public static (double Total, AllyList Contributors) Strength(WarField field, Front front)
        {
            double rate = field.Diplomacy?.Rules.Bilateral.AllyCombatContribution ?? 0.0;
            var contributors = new AllyList();
            if (rate <= 0.0)
            {
                return (0.0, contributors);
            }

            double sum = 0.0;
            foreach (Country ally in DefendingAllies(field, front))
            {
                double strength = AllyStrength(field, ally);
                if (strength > 0.0)
                {
                    contributors.Add((ally, strength));
                    sum += strength;
                }
            }

            return (sum * rate, contributors);
        }

        public static double ApplyLossShare(WarField field, double totalLosses, AllyList contributors)
        {
            double share = field.Diplomacy?.Rules.Bilateral.AllyLossShare ?? 0.0;
            if (contributors.Count == 0 || share <= 0.0 || totalLosses <= 0.0)
            {
                return totalLosses;
            }

            double totalStrength = contributors.Sum(item => item.Strength);
            if (totalStrength <= 0.0)
            {
                return totalLosses;
            }

            double allyPool = totalLosses * Math.Clamp(share, 0.0, 1.0);
            for (int index = 0; index < contributors.Count; index++)
            {
                (Country ally, double strength) = contributors[index];
                ally.Ledger.Remove(field.Rules.Stocks.TroopsId, allyPool * (strength / totalStrength));
            }

            return totalLosses - allyPool;
        }

        public static double TheaterCapacity(WarField field, Front front, TheaterRule rule, double weeks)
        {
            double rate = field.Diplomacy?.Rules.Bilateral.AllyCombatContribution ?? 0.0;
            if (rate <= 0.0)
            {
                return 0.0;
            }

            double total = 0.0;
            foreach (Country ally in DefendingAllies(field, front))
            {
                StockLedger ledger = ally.Ledger;
                double stock = ledger.Get(rule.StockId);
                double ready = stock * Supply.Ratio(ledger, field.Rules, stock * weeks) * rate;
                if (ready > 0.0)
                {
                    double fraction = 1.0 - Math.Pow(1.0 - rule.Cost, weeks);
                    ledger.Remove(rule.StockId, ready * fraction);
                    total += ready * TechScale.Read(ally, TechTargets.Air);
                }
            }

            return total;
        }

        public static void ApplyMonthlyRelations(WarField field)
        {
            double gain = field.Diplomacy?.Rules.Bilateral.AllyWarRelationGain ?? 0.0;
            if (gain <= 0.0)
            {
                return;
            }

            foreach (Front front in field.Book.Fronts)
            {
                foreach (string allyId in DefendingAllies(field, front).Select(ally => ally.CountryId))
                {
                    var defenderCause = new RelationCause(RelationKinds.Alliance, allyId, gain);
                    var allyCause = new RelationCause(RelationKinds.Alliance, front.SideB, gain);
                    field.Relations.Nudge(front.SideB, allyId, defenderCause);
                    field.Relations.Nudge(allyId, front.SideB, allyCause);
                }
            }
        }

        private static bool IsEligibleDefenderAlly(WarField field, Front front, DiplomacyBook book, string allyId)
        {
            if (allyId == front.SideA || allyId == front.SideB)
            {
                return false;
            }

            Country ally = field.Countries[allyId];
            if (ally.Provinces.Count > 0 && !field.Map.Holds(allyId))
            {
                return false;
            }

            bool alliedToDefender =
                book.HasAlliance(front.SideB, allyId) || book.Organizations.HasSharedDefense(front.SideB, allyId);
            bool alliedToAttacker = book.HasAlliance(front.SideA, allyId);
            bool fightingDefender = field.Book.FrontOf(allyId)?.Involves(front.SideB) == true;
            return alliedToDefender && !alliedToAttacker && !fightingDefender;
        }

        private static double AllyStrength(WarField field, Country ally)
        {
            string id = ally.CountryId;
            double troops = ally.Ledger.Get(field.Rules.Stocks.TroopsId);
            if (troops <= 0.0)
            {
                return 0.0;
            }

            double supply = Supply.Ratio(ally.Ledger, field.Rules, troops);
            double ratio = ally.Modifiers.Resolve(MilitaryKeys.SupplyAccess, supply);
            double factor = Supply.Factor(ratio, field.Rules) * field.TechOf(id);
            return ForceRule.EffectiveStrength(ally, field.Rules, field.Quality(id), factor);
        }
    }
}
