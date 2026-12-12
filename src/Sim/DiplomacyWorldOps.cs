using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Countries = System.Collections.Generic.IReadOnlyDictionary<string, GS.Core.Country>;
using Entries = System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<string, double>>;
using Expiries = System.Collections.Generic.Dictionary<string, int>;
using ScoreEntry = System.Collections.Generic.KeyValuePair<string, double>;
using Step = GS.Sim.DiplomacyStep;

namespace GS.Sim
{
    internal static class DiplomacyWorldOps
    {
        public static void ApplyMonthly(DiplomacyBook book, Country country, string moneyStockId)
        {
            string id = country.CountryId;
            int commitments = book.AlliesOf(id).Count + book.Organizations.ForCountry(id).Count;
            double over = book.Organizations.Rules.Overstretch.DuesRate(commitments);
            double duesRate = book.Organizations.DuesShare(id) + over;
            if (duesRate > 0.0)
            {
                double dues = country.Ledger.Get(moneyStockId) * duesRate / TickScheduler.MonthsPerYear;
                country.Ledger.Remove(moneyStockId, dues);
            }
        }

        public static double SovereigntyPenalty(DiplomacyBook book, string countryId)
        {
            OrganizationRules rules = book.Organizations.Rules;
            double orgPenalty = book
                .Organizations.ForCountry(countryId)
                .Sum(org => rules.TypeOf(org.TypeId)?.SovereigntyCapitalPenalty ?? 0.0);
            int commitments = book.AlliesOf(countryId).Count + book.Organizations.ForCountry(countryId).Count;
            return orgPenalty + rules.Overstretch.CapitalPenalty(commitments);
        }

        public static void SyncCountry(Step step, ModelSet models, string countryId)
        {
            Country? country = step.IsForecast
                ? models.War.FindCountry(countryId)
                : models.ById.GetValueOrDefault(countryId);
            if (country != null)
            {
                SyncCountryModifiers(step.Book, country);
            }
        }

        public static void SyncCountryModifiers(DiplomacyBook book, Country country)
        {
            country.Modifiers.RemoveSource(DiplomacyKeys.OrganizationSource);
            double research = 1.0;
            double defense = 1.0;
            double stability = 0.0;
            foreach (Organization org in book.Organizations.ForCountry(country.CountryId))
            {
                OrganizationTypeRule? type = book.Organizations.Rules.TypeOf(org.TypeId);
                if (type != null)
                {
                    research *= type.ResearchMultiplier;
                    defense *= type.DefenseMultiplier;
                    stability += type.StabilityAddend;
                }
            }

            PutModifier(country, DiplomacyKeys.ResearchTarget, research, 0.0);
            PutModifier(country, MilitaryKeys.QualityPower, defense, 0.0);
            PutModifier(country, SocietyKeys.Stability, 1.0, stability);
        }

        public static void CleanExtinct(DiplomacyStep step, ModelSet models, Expiries propaganda)
        {
            foreach (string id in models.Countries.Select(item => item.CountryId).Where(id => !models.IsLive(id)))
            {
                step.Book.RemoveCountry(id);
                propaganda.Remove(id);
            }
        }

        public static void ExpirePropaganda(int year, Countries byId, Expiries propaganda)
        {
            foreach (string id in propaganda.Where(item => item.Value <= year).Select(item => item.Key).ToList())
            {
                propaganda.Remove(id);
                if (byId.TryGetValue(id, out Country? target))
                {
                    target.Modifiers.RemoveSource(DiplomacyKeys.PropagandaSource);
                }
            }
        }

        public static void ApplyBalancing(DiplomacyStep step, RelationBook relations)
        {
            BalancingRules rules = step.Rules.Balancing;
            if (!rules.IsActive || step.LatestScores.Count < 2)
            {
                return;
            }

            List<ScoreEntry> ordered = step.LatestScores.OrderBy(item => item.Key, StringComparer.Ordinal).ToList();
            foreach (ScoreEntry super in ordered.Where(item => item.Value >= rules.SuperpowerMinScore))
            {
                ApplyRivalryFor(step, relations, super, ordered);
            }
        }

        public static void HandleBetrayal(DiplomacyStep step, WarField field, string attackerId, string targetId)
        {
            bool wasBilateral = step.Book.RemoveAlliance(attackerId, targetId);
            step.Book.RemoveTradePact(attackerId, targetId);
            bool wasOrg = LeaveSharedDefense(step, attackerId, targetId, field.Countries);
            if (!wasBilateral && !wasOrg)
            {
                return;
            }

            PenalizeBetrayal(step, field, attackerId);
            step.Record(new DiplomacyRecord(field.Year, attackerId, targetId, "pengkhianatan") { Detail = targetId });
        }

        private static void ApplyRivalryFor(Step step, RelationBook rels, ScoreEntry super, Entries all)
        {
            BalancingRules rules = step.Rules.Balancing;
            foreach (ScoreEntry other in all)
            {
                double penalty =
                    other.Key != super.Key && rels.Ids.Contains(other.Key)
                        ? BalancingMath.RivalryPenalty(rules, super.Value, other.Value)
                        : 0.0;
                if (penalty >= 0.0)
                {
                    continue;
                }

                rels.Nudge(other.Key, super.Key, new RelationCause(RelationKinds.Rivalry, super.Key, penalty));
                rels.Nudge(super.Key, other.Key, new RelationCause(RelationKinds.Rivalry, other.Key, penalty));
                var record = new DiplomacyRecord(step.Year, other.Key, super.Key, "balancing");
                record.Detail = RelationKinds.Rivalry;
                step.Record(record);
            }
        }

        private static bool LeaveSharedDefense(Step step, string attacker, string target, Countries countries)
        {
            OrganizationBook orgs = step.Book.Organizations;
            var toLeave = orgs.ForCountry(attacker)
                .Where(org => org.Contains(target) && orgs.Rules.TypeOf(org.TypeId)?.SharedDefense == true)
                .ToList();
            foreach (Organization org in toLeave)
            {
                List<string> members = org.Members.ToList();
                orgs.Leave(org.OrganizationId, attacker);
                foreach (string memberId in members)
                {
                    if (countries.TryGetValue(memberId, out Country? member))
                    {
                        SyncCountryModifiers(step.Book, member);
                    }
                }
            }

            return toLeave.Count > 0;
        }

        private static void PenalizeBetrayal(Step step, WarField field, string attackerId)
        {
            double relationPenalty = step.Rules.Bilateral.BetrayalRelationPenalty;
            if (relationPenalty > 0.0)
            {
                var cause = new RelationCause(RelationKinds.Alliance, attackerId, -relationPenalty);
                foreach (string otherId in field.Relations.Ids.Where(id => id != attackerId && field.Map.Holds(id)))
                {
                    field.Relations.Nudge(otherId, attackerId, cause);
                }
            }

            double repPenalty = step.Rules.Bilateral.BetrayalReputationPenalty;
            string stockId = step.Rules.Espionage.ReputationStockId;
            if (repPenalty <= 0.0 || string.IsNullOrEmpty(stockId))
            {
                return;
            }

            if (field.Countries.TryGetValue(attackerId, out Country? actor))
            {
                actor.Ledger.Remove(stockId, repPenalty);
            }
        }

        private static void PutModifier(Country country, string target, double mult, double addend)
        {
            double delta = target == SocietyKeys.Stability ? addend : mult - 1.0;
            if (Math.Abs(delta) > 1e-9)
            {
                country.Modifiers.Put(new Modifier(DiplomacyKeys.OrganizationSource, target, mult, addend));
            }
        }
    }
}
