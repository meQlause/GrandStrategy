using System;
using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using Candidates = System.Collections.Generic.IReadOnlyList<GS.Actors.Candidate>;

namespace GS.Sim
{
    internal static class DiplomacyMoveOps
    {
        public static Candidates BuildOptions(ModelSet models, Country country, ForecastPlan plan, double scale)
        {
            string id = country.CountryId;
            List<string> partners = plan.Partners.OrderBy(item => item, StringComparer.Ordinal).ToList();
            var context = new DiplomacyContext(models.Diplomacy.Book, models.Trade.Relations, id, plan.Key.Year);
            context.WithIdentity(country.Identity, models.ById, models.Content.Identity);
            double money = country.Ledger.Get(models.Finance.Rules.Money.FundsStockId);
            var combined = new List<Candidate> { Candidate.Keep };
            AppendNonKeep(combined, DiplomacyCandidates.Build(context, partners, scale));
            AppendNonKeep(combined, OrganizationCandidates.Build(context, partners, scale));
            AppendNonKeep(combined, EspionageCandidates.Build(context, partners, scale, money));
            int limit = models.Content.World.Politics.Actors.Scoring.Forecast.Scale.Think.MaxCandidates;
            return combined.Count > limit ? combined.Take(limit).ToList() : combined;
        }

        public static double MoveCost(DiplomacyStep step, DiplomacyMove move, double scale)
        {
            DiplomacyRules rules = step.Rules;
            return move.Kind switch
            {
                DiplomacyMoveKind.ProposeAlliance => rules.Bilateral.ProposeAllianceCost * scale,
                DiplomacyMoveKind.BreakAlliance => rules.Bilateral.BreakAllianceCost * scale,
                DiplomacyMoveKind.ProposeTradePact => rules.Bilateral.ProposeTradePactCost * scale,
                DiplomacyMoveKind.BreakTradePact => rules.Bilateral.BreakTradePactCost * scale,
                DiplomacyMoveKind.CreateOrganization => OrgCost(step, move.ExtraId, 0) * scale,
                DiplomacyMoveKind.JoinOrganization => OrgCostById(step, move.TargetId, 1) * scale,
                DiplomacyMoveKind.LeaveOrganization => OrgCostById(step, move.TargetId, 2) * scale,
                DiplomacyMoveKind.RunEspionage => EspionageCost(rules.Espionage, move.ExtraId) * scale,
                _ => -1.0,
            };
        }

        public static bool HasLiveCountryTarget(ModelSet models, string actorId, DiplomacyMove move)
        {
            bool needsCountry =
                move.Kind
                is DiplomacyMoveKind.ProposeAlliance
                    or DiplomacyMoveKind.ProposeTradePact
                    or DiplomacyMoveKind.BreakAlliance
                    or DiplomacyMoveKind.BreakTradePact
                    or DiplomacyMoveKind.CreateOrganization
                    or DiplomacyMoveKind.RunEspionage;
            return !needsCountry || (move.TargetId != actorId && models.IsLive(move.TargetId));
        }

        public static DiplomacySnapshot ReadSnapshot(DiplomacyBook book, string countryId)
        {
            IReadOnlyList<string> allies = book.AlliesOf(countryId);
            IReadOnlyList<string> partners = book.TradePartnersOf(countryId);
            IReadOnlyList<Organization> orgs = book.Organizations.ForCountry(countryId);
            return new DiplomacySnapshot
            {
                AllianceCount = allies.Count,
                TradePactCount = partners.Count,
                OrganizationCount = orgs.Count,
                PendingOfferCount = book.Offers.Count(offer => offer.TargetId == countryId),
                Allies = allies,
                TradePartners = partners,
                OrganizationNames = orgs.Select(org => org.Name).ToList(),
            };
        }

        public static double FallbackScore(ModelSet models, string countryId)
        {
            string popId = models.Content.World.Population.PopulationStockId;
            double maxPop = models.LiveCountries().Select(item => item.Ledger.Get(popId)).DefaultIfEmpty(0.0).Max();
            return maxPop > 0.0 && models.ById.TryGetValue(countryId, out Country? self)
                ? Math.Clamp(self.Ledger.Get(popId) / maxPop, 0.0, 1.0)
                : 0.0;
        }

        private static void AppendNonKeep(List<Candidate> target, Candidates built)
        {
            for (int index = 0; index < built.Count; index++)
            {
                if (built[index].Label.Kind != CandidateKind.Keep)
                {
                    target.Add(built[index]);
                }
            }
        }

        private static double OrgCostById(DiplomacyStep step, string orgId, int kind)
        {
            Organization? org = step.Book.Organizations.Find(orgId);
            return org == null ? -1.0 : OrgCost(step, org.TypeId, kind);
        }

        private static double OrgCost(DiplomacyStep step, string? typeId, int kind)
        {
            OrganizationTypeRule? type = typeId == null ? null : step.Rules.Organizations.TypeOf(typeId);
            if (type == null)
            {
                return -1.0;
            }

            return kind switch
            {
                0 => type.CreateCost,
                1 => type.JoinCost,
                _ => type.LeaveCost,
            };
        }

        private static double EspionageCost(EspionageRules rules, string? opId)
        {
            EspionageOperationRule? operation = opId == null ? null : rules.OperationOf(opId);
            return operation?.CapitalCost ?? -1.0;
        }
    }
}
