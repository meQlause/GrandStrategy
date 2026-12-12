using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Trade;
using Nodes = System.Collections.Generic.IReadOnlyList<GS.Sim.MigrationNode>;
using Option = System.Collections.Generic.KeyValuePair<GS.Sim.MigrationNode, GS.Core.MigrationAppeal>;

namespace GS.Sim
{
    internal sealed class MigrationStep
    {
        private readonly PopulationRules _population;
        private readonly MigrationRules _rules;
        private readonly IdentityRules _identityRules;

        public MigrationStep(PopulationRules population, IdentityRules? identityRules = null)
        {
            _population = population;
            _rules = population.Migration;
            _identityRules = identityRules ?? IdentityRules.None;
        }

        public IReadOnlyList<MigrationFlow> Run(Nodes nodes, TradeWorld trade)
        {
            if (!_rules.IsActive)
            {
                return new List<MigrationFlow>();
            }

            bool tracksIdentity = _identityRules.IsActive && nodes.Any(node => !node.Identity.IsEmpty);
            Dictionary<string, double>? population = tracksIdentity
                ? nodes.ToDictionary(node => node.CountryId, node => node.Ledger.Get(_population.PopulationStockId))
                : null;
            var routes = new List<MigrationRoute>();
            var volumes = new Dictionary<string, double>();
            foreach (MigrationNode origin in nodes)
            {
                volumes[origin.CountryId] = Depart(origin);
                routes.AddRange(Routes(origin, nodes, trade, volumes[origin.CountryId]));
            }

            foreach (MigrationNode target in nodes)
            {
                Admit(target, routes.Where(route => route.Target == target).ToList());
            }

            IReadOnlyList<MigrationFlow> flows = Settle(nodes, routes, volumes);
            if (population != null && flows.Count > 0)
            {
                IdentityMixer.Apply(nodes, flows, population, _population.PopulationStockId);
            }

            return flows;
        }

        private static MigrationRoute Route(MigrationNode origin, Option item, double share)
        {
            double wanted = share * Math.Min(1.0, item.Value.Total);
            return new MigrationRoute(origin, item.Key, wanted, item.Value.Cause);
        }

        private double Depart(MigrationNode origin)
        {
            string people = _population.PopulationStockId;
            double rate = _rules.Push.Rate(origin.Levels, origin.IsCrisis);
            return origin.Ledger.Remove(people, origin.Ledger.Get(people) * rate) + origin.Emigrants;
        }

        private List<MigrationRoute> Routes(MigrationNode origin, Nodes nodes, TradeWorld trade, double volume)
        {
            var open = nodes.Where(node => node != origin && node.Policy.Cap > 0.0);
            var appeals = new List<Option>();
            foreach (MigrationNode target in open)
            {
                MigrationAppeal appeal = Appeal(origin, target, trade);
                if (appeal.Total > 0.0)
                {
                    appeals.Add(new Option(target, appeal));
                }
            }

            double norm = Math.Max(1.0, appeals.Sum(item => Math.Min(1.0, item.Value.Total)));
            return appeals.Select(item => Route(origin, item, volume / norm)).ToList();
        }

        private MigrationAppeal Appeal(MigrationNode origin, MigrationNode target, TradeWorld trade)
        {
            double relation = trade.Relations.Get(target.CountryId, origin.CountryId);
            double weight = _identityRules.Get(IdentityKeys.Migration);
            if (weight > 0.0)
            {
                double affinity = origin.Identity.Relatedness(target.Identity, origin.CountryId, target.CountryId);
                relation = RelationRules.Clamp(relation + (affinity * weight));
            }

            double distance = trade.LinkCost(origin.CountryId, target.CountryId);
            return _rules.Pull.Appeal(origin.Levels, target.Levels, new MigrationTie(relation, distance));
        }

        private void Admit(MigrationNode target, List<MigrationRoute> routes)
        {
            double room = target.Policy.Room(target.Ledger.Get(_population.PopulationStockId));
            var demands = routes.Select(route => new MigrationDemand(route.Wanted, Educated(route.Origin))).ToList();
            IReadOnlyList<double> accepted = MigrationAllocator.Accept(demands, room, target.Policy.Selectivity);
            for (int index = 0; index < routes.Count; index++)
            {
                routes[index].Accepted = accepted[index];
            }
        }

        private double Educated(MigrationNode origin)
        {
            double people = origin.Ledger.Get(_population.PopulationStockId);
            double schooling = people > 0.0 ? origin.Ledger.Get(_rules.Stocks.EducationId) / people : 0.0;
            return _rules.Stocks.Educated(schooling);
        }

        private List<MigrationFlow> Settle(Nodes nodes, List<MigrationRoute> routes, Dictionary<string, double> volumes)
        {
            var flows = new List<MigrationFlow>();
            foreach (MigrationRoute route in routes.Where(route => route.Accepted > 0.0))
            {
                MigrationSettle.Move(route, _population, _rules.Stocks);
                string origin = route.Origin.CountryId;
                flows.Add(new MigrationFlow(origin, route.Target.CountryId, route.Accepted, route.Cause));
                flows[flows.Count - 1].IsRefugee = route.Origin.IsCrisis;
            }

            foreach (MigrationNode node in nodes)
            {
                double accepted = routes.Where(route => route.Origin == node).Sum(route => route.Accepted);
                node.Ledger.Add(_population.PopulationStockId, Math.Max(0.0, volumes[node.CountryId] - accepted));
            }

            return flows;
        }
    }
}
