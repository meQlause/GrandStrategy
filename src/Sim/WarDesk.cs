using System;
using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;
using Steps = System.Collections.Generic.IReadOnlyDictionary<string, int>;

namespace GS.Sim
{
    internal sealed partial class WarDesk
    {
        private readonly ModelSet _models;
        private readonly Func<string, Government> _governments;
        private readonly DecisionDesk _decisions;
        private readonly long _seed;
        private readonly HashSet<PeaceOffer> _awaiting = new HashSet<PeaceOffer>();

        public WarDesk(ModelSet models, Func<string, Government> governments, DecisionDesk decisions, long seed)
        {
            _models = models;
            _governments = governments;
            _decisions = decisions;
            _seed = seed;
        }

        public Func<string, bool> IsManual { get; set; } = _ => false;

        public void Decide(Country country, StreamKey key)
        {
            Decide(country, ForecastPlans.For(_models, country, key));
        }

        public void Decide(Country country, ForecastPlan plan)
        {
            if (!_models.War.IsActive)
            {
                return;
            }

            var screened = Moves(country, plan.Key.Year).Where(item => KeepMove(item, plan.Partners)).ToList();
            Consider(country, plan, screened);
        }

        public void Resolve(int year)
        {
            WarStep war = _models.War;
            var countries = _models.Countries.ToList();
            foreach (PeaceOffer offer in war.Book.Offers.ToList())
            {
                if (!_models.IsLive(offer.TargetId) || IsForPlayer(offer))
                {
                    Age(offer);
                    continue;
                }

                int index = countries.FindIndex(item => item.CountryId == offer.TargetId);
                var options = WarCandidates.Accept(offer);
                ForecastPlan plan = ForecastPlans.For(_models, countries[index], new StreamKey(_seed, year, index));
                Consider(countries[index], plan, options);
                war.Book.Withdraw(offer);
            }
        }

        private static bool KeepMove(Candidate candidate, ISet<string> partners)
        {
            WarMove? move = candidate.Edit.War;
            return move == null || move.Kind != WarMoveKind.Declare || partners.Contains(move.TargetId);
        }

        private static bool CanFundAid(Country donor, AidPackage package)
        {
            return donor.Ledger.Get(package.MoneyStockId) >= package.Money
                && donor.Ledger.Get(package.GoodsStockId) >= package.Goods;
        }

        private IReadOnlyList<Candidate> Moves(Country country, int year)
        {
            WarStep war = _models.War;
            string id = country.CountryId;
            NuclearRules nuclear = war.Rules.Combat.Field.Nuclear;
            bool hasTech =
                nuclear.IsActive
                && _models.Research != null
                && _models.Research.Tier(id, nuclear.Delivery.BranchId) >= nuclear.Delivery.MinTier;
            double warheads = nuclear.IsActive ? country.Ledger.Get(nuclear.Delivery.StockId) : 0.0;
            var context = new WarContext(war.Rules, war.Map, war.Book, id)
                .WithNuclear(hasTech, warheads)
                .WithAid(AidTargets(war, country))
                .WithProxy(ProxyTargets(war, country))
                .WithIdentity(country.Identity)
                .WithDeterrence(target => TechScale.Read(_models.ById[target], TechTargets.Deterrence))
                .WithYear(year);
            Steps steps = _models.Finance.Policy(id).Steps;
            return WarCandidates.Build(context, steps, Scale(id));
        }

        private double Scale(string countryId)
        {
            double direction = _models.Society.Read(countryId).Direction;
            return _models.Content.World.Politics.Actors.Policy.CostScale.PowerAt(direction);
        }

        private IReadOnlyCollection<string> AidTargets(WarStep war, Country donor)
        {
            AidRules aid = war.Rules.Aid;
            if (!aid.IsActive || war.Damage.IsEmpty || !CanFundAid(donor, aid.Package))
            {
                return Array.Empty<string>();
            }

            Front? front = war.Book.FrontOf(donor.CountryId);
            HashSet<string> pool = ActivePartners.For(_models, donor.CountryId);
            foreach (Front active in war.Book.Fronts)
            {
                pool.Add(active.SideA);
                pool.Add(active.SideB);
            }

            return pool.Where(id => id != donor.CountryId && _models.IsLive(id) && front?.Involves(id) != true)
                .Select(id => (Id: id, Damage: war.Damage.MaxNonRadiation(war.Map, id)))
                .Where(item => item.Damage >= aid.MinDamage)
                .OrderByDescending(item => item.Damage)
                .ThenBy(item => item.Id, StringComparer.Ordinal)
                .Take(aid.MaxTargets)
                .Select(item => item.Id)
                .ToList();
        }

        private IReadOnlyCollection<string> ProxyTargets(WarStep war, Country donor)
        {
            ProxyRules proxy = war.Rules.Proxy;
            if (!proxy.IsActive || !ProxyAction.CanFund(donor, war.Rules.Stocks, proxy))
            {
                return Array.Empty<string>();
            }

            var targets = new List<string>();
            string self = donor.CountryId;
            foreach (Front front in war.Book.Fronts.Where(item => !item.Involves(self)))
            {
                if (_models.Trade.Relations.Get(self, front.SideB) < proxy.MaxEnemyRelation)
                {
                    targets.Add(front.SideA);
                }

                if (_models.Trade.Relations.Get(self, front.SideA) < proxy.MaxEnemyRelation)
                {
                    targets.Add(front.SideB);
                }
            }

            return targets;
        }

        private void Consider(Country country, ForecastPlan plan, IReadOnlyList<Candidate> all)
        {
            Verdict? verdict = _decisions.Decide(country, all, plan);
            if (verdict != null)
            {
                Adopt(country, verdict.Chosen, verdict.Motives, plan.Key.Year);
            }
        }

        private bool Adopt(Country country, Candidate chosen, IReadOnlyList<ScoreTerm> motives, int year)
        {
            Government government = _governments(country.CountryId);
            WarMove? move = chosen.Edit.War;
            if (move == null || !government.TrySpend(chosen.Cost, CapitalReasons.War))
            {
                return false;
            }

            string id = country.CountryId;
            _models.War.SetYear(year);
            if (move.Kind == WarMoveKind.Propose)
            {
                _models.War.Offer(move, id);
            }
            else
            {
                _models.War.Apply(move, id, motives);
            }

            if (chosen.Edit.Changes.Count > 0)
            {
                government.Queue.Add(new PolicyEdit(chosen.Edit.Changes, null), chosen.DelayMonths);
            }

            return true;
        }
    }
}
