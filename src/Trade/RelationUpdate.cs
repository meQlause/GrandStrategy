using System.Collections.Generic;
using GS.Core;

namespace GS.Trade
{
    internal sealed class RelationUpdate
    {
        private readonly MarketContext _context;
        private readonly RelationBook _book;

        public RelationUpdate(MarketContext context)
        {
            _context = context;
            _book = context.Links.Relations;
        }

        public void Apply(IReadOnlyList<Participant> all)
        {
            ApplySanctionsAndBans(all);
            ApplyTradeAndTariffs(all);
            ApplyTradePacts(all);
            _book.Settle();
        }

        private void ApplySanctionsAndBans(IReadOnlyList<Participant> all)
        {
            for (int index = 0; index < all.Count; index++)
            {
                Participant actor = all[index];
                int bans = CountBans(actor);
                bool hasSanction = HasAnySanction(actor, all);
                if (bans > 0 || hasSanction)
                {
                    ImposeOnTargets(actor, all, bans, hasSanction);
                }
            }
        }

        private void ImposeOnTargets(Participant actor, IReadOnlyList<Participant> all, int bans, bool hasSanction)
        {
            RelationImpacts impacts = _context.Rules.Relations.Impacts;
            for (int index = 0; index < all.Count; index++)
            {
                Participant target = all[index];
                if (actor.CountryId == target.CountryId)
                {
                    continue;
                }

                if (hasSanction && _context.IsSanctioning(actor, target))
                {
                    Hit(actor.CountryId, target.CountryId, RelationKinds.Sanction, impacts.Sanction);
                    _context.Diplomacy?.RemoveTradePact(actor.CountryId, target.CountryId);
                }

                for (int ban = 0; ban < bans; ban++)
                {
                    Hit(actor.CountryId, target.CountryId, RelationKinds.Ban, impacts.Ban);
                }
            }
        }

        private void ApplyTradeAndTariffs(IReadOnlyList<Participant> all)
        {
            RelationImpacts impacts = _context.Rules.Relations.Impacts;
            foreach ((string first, string second) in _context.Flows.TradedPairs)
            {
                Hit(first, second, RelationKinds.Trade, impacts.Trade);
                Hit(second, first, RelationKinds.Trade, impacts.Trade);
            }

            if (_context.Flows.BoughtEntries.Count == 0)
            {
                return;
            }

            var byId = new Dictionary<string, Participant>(all.Count);
            for (int index = 0; index < all.Count; index++)
            {
                byId[all[index].CountryId] = all[index];
            }

            foreach ((string buyer, string seller, string stockId) in _context.Flows.BoughtEntries)
            {
                bool hasBuyer = byId.TryGetValue(buyer, out Participant? actor);
                bool hasSeller = byId.TryGetValue(seller, out Participant? partner);
                if (hasBuyer && hasSeller && _context.IsHighTariff(actor, partner, stockId))
                {
                    Hit(buyer, seller, RelationKinds.Tariff, impacts.Tariff);
                }
            }
        }

        private void ApplyTradePacts(IReadOnlyList<Participant> all)
        {
            DiplomacyBook? diplomacy = _context.Diplomacy;
            if (diplomacy == null || diplomacy.Rules.TradePactMonthlyRelationDrift <= 0.0)
            {
                return;
            }

            double drift = diplomacy.Rules.TradePactMonthlyRelationDrift;
            for (int first = 0; first < all.Count; first++)
            {
                for (int second = first + 1; second < all.Count; second++)
                {
                    if (_context.HasTradePact(all[first], all[second]))
                    {
                        Hit(all[first].CountryId, all[second].CountryId, RelationKinds.TradePact, drift);
                        Hit(all[second].CountryId, all[first].CountryId, RelationKinds.TradePact, drift);
                    }
                }
            }
        }

        private int CountBans(Participant actor)
        {
            int count = 0;
            IReadOnlyList<string> tradable = _context.Rules.Tradable;
            for (int index = 0; index < tradable.Count; index++)
            {
                if (_context.IsBanned(actor, tradable[index]))
                {
                    count++;
                }
            }

            return count;
        }

        private bool HasAnySanction(Participant actor, IReadOnlyList<Participant> all)
        {
            if (!actor.HasSanctions)
            {
                return false;
            }

            for (int index = 0; index < all.Count; index++)
            {
                string otherId = all[index].CountryId;
                if (otherId != actor.CountryId && _context.IsSanctioning(actor, all[index]))
                {
                    return true;
                }
            }

            return false;
        }

        private void Hit(string actorId, string targetId, string kind, double amount)
        {
            if (_book.HasHistory)
            {
                _book.Nudge(targetId, actorId, new RelationCause(kind, actorId, amount));
                return;
            }

            _book.Shift((targetId, actorId), amount);
        }
    }
}
