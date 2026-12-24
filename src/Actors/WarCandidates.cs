using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Steps = System.Collections.Generic.IReadOnlyDictionary<string, int>;

namespace GS.Actors
{
    public static class WarCandidates
    {
        public static IReadOnlyList<Candidate> Build(WarContext context, Steps steps, double costScale)
        {
            WarContext world = context ?? throw new ArgumentNullException(nameof(context));
            var all = new List<Candidate> { Candidate.Keep };
            if (!world.Rules.IsActive)
            {
                return all;
            }

            IReadOnlyList<Front> fronts = world.Book.FrontsOf(world.SelfId);
            if (fronts.Count == 0 && !world.Book.Postwar.IsOccupied(world.SelfId))
            {
                all.AddRange(Targets(world).Select(target => Declare(world, target, steps, costScale)));
            }

            foreach (string enemyId in fronts.Select(item => item.Other(world.SelfId)))
            {
                all.AddRange(Terms(world, enemyId).Select(item => Propose(world, (enemyId, item), costScale)));
                all.AddRange(NuclearMoves(world, enemyId, costScale));
            }

            all.AddRange(AidMoves(world, costScale));
            all.AddRange(ProxyMoves(world, costScale));
            return all;
        }

        public static IReadOnlyList<Candidate> Accept(PeaceOffer offer)
        {
            PeaceOffer made = offer ?? throw new ArgumentNullException(nameof(offer));
            var move = new WarMove(WarMoveKind.Accept, made.ProposerId, made.Terms);
            var accept = Make(CandidateKind.Peace, move, 0.0, new Dictionary<string, int>());
            return new List<Candidate> { Candidate.Keep, accept };
        }

        private static IEnumerable<string> Targets(WarContext world)
        {
            TerritoryMap map = world.Map;
            var held = map.HeldBy(world.SelfId).ToList();
            var land = held.SelectMany(id => map.Province(id).NeighbourIds);
            var zones = held.SelectMany(id => map.Province(id).Traits.SeaZones)
                .Where(world.Rules.Combat.Field.Naval.Zones.Contains)
                .Distinct();
            var sea = zones.SelectMany(map.CoastalIn);
            return land.Concat(sea)
                .Select(map.Controller)
                .Where(other => CanTarget(world, other))
                .Distinct()
                .OrderBy(other => other, StringComparer.Ordinal);
        }

        private static bool CanTarget(WarContext world, string other)
        {
            return other != world.SelfId
                && !world.Book.IsAtWar(other)
                && !world.Book.Postwar.IsOccupied(other)
                && !world.Book.HasTruce(world.SelfId, other, world.Year);
        }

        private static IEnumerable<PeaceTerms> Terms(WarContext world, string enemyId)
        {
            yield return PeaceTerms.StatusQuo;
            if (world.Map.Gains(world.SelfId, enemyId).Any() || world.Map.Gains(enemyId, world.SelfId).Any())
            {
                yield return PeaceTerms.KeepOccupied;
            }
        }

        private static Candidate Declare(WarContext world, string targetId, Steps steps, double costScale)
        {
            var changes = new Dictionary<string, int>();
            WarCosts costs = world.Rules.Terms.Costs;
            if (steps.TryGetValue(MilitaryKeys.Mobilization, out int now) && now < costs.DeclareStep)
            {
                changes[MilitaryKeys.Mobilization] = costs.DeclareStep;
            }

            var move = new WarMove(WarMoveKind.Declare, targetId, PeaceTerms.StatusQuo);
            double fear = world.Deterrence(targetId);
            double cost = costs.DeclareCost * costScale * fear * (1.0 - KinDiscount(world, targetId));
            return Make(CandidateKind.War, move, cost, changes);
        }

        private static double KinDiscount(WarContext world, string targetId)
        {
            double discount = world.Rules.Identity.Get(IdentityKeys.KinWarCostDiscount);
            if (discount <= 0.0 || world.SelfIdentity.IsEmpty)
            {
                return 0.0;
            }

            double threshold = world.Rules.Identity.KinThreshold;
            return world.Map.HeldBy(targetId).Any(id => IsKin(world, id, threshold)) ? discount : 0.0;
        }

        private static bool IsKin(WarContext world, string provinceId, double threshold)
        {
            IdentityProfile local = world.Map.Province(provinceId).Traits.Identity;
            return !local.IsEmpty && local.Relatedness(world.SelfIdentity, string.Empty, world.SelfId) >= threshold;
        }

        private static Candidate Propose(WarContext world, (string EnemyId, PeaceTerms Terms) deal, double costScale)
        {
            var move = new WarMove(WarMoveKind.Propose, deal.EnemyId, deal.Terms);
            double cost = world.Rules.Terms.Costs.PeaceCost * costScale;
            return Make(CandidateKind.Peace, move, cost, new Dictionary<string, int>());
        }

        private static Candidate Make(CandidateKind kind, WarMove move, double cost, Steps changes)
        {
            string subject = move.Kind + ":" + move.TargetId + ":" + move.Terms;
            var label = new CandidateLabel(kind, subject, 0.0, new List<LeverMove>());
            return new Candidate(label, new PolicyEdit(changes, null, move), cost, 0);
        }

        private static IEnumerable<Candidate> NuclearMoves(WarContext world, string enemyId, double costScale)
        {
            NuclearRules nuclear = world.Rules.Combat.Field.Nuclear;
            if (!nuclear.IsActive || !world.HasNuclearTech || world.NuclearWarheads <= 0.0)
            {
                yield break;
            }

            NuclearEscalation escalation = nuclear.Escalation;
            yield return NuclearMove(WarMoveKind.NuclearThreat, enemyId, escalation.Threat.CapitalCost * costScale);
            if (world.NuclearWarheads >= escalation.Tactical.Payload.Warheads)
            {
                double cost = escalation.Tactical.Costs.CapitalCost * costScale;
                yield return NuclearMove(WarMoveKind.NuclearTactical, enemyId, cost);
            }

            if (world.NuclearWarheads >= escalation.Strategic.Payload.Warheads)
            {
                double cost = escalation.Strategic.Costs.CapitalCost * costScale;
                yield return NuclearMove(WarMoveKind.NuclearStrategic, enemyId, cost);
            }
        }

        private static Candidate NuclearMove(WarMoveKind kind, string enemyId, double cost)
        {
            var move = new WarMove(kind, enemyId, PeaceTerms.StatusQuo);
            return Make(CandidateKind.War, move, cost, new Dictionary<string, int>());
        }

        private static IEnumerable<Candidate> AidMoves(WarContext world, double costScale)
        {
            AidRules aid = world.Rules.Aid;
            if (!aid.IsActive)
            {
                yield break;
            }

            Front? front = world.Book.FrontOf(world.SelfId);
            double cost = aid.Cost * costScale;
            foreach (string targetId in world.AidTargets.Where(id => id != world.SelfId && front?.Involves(id) != true))
            {
                var move = new WarMove(WarMoveKind.SendAid, targetId, PeaceTerms.StatusQuo);
                yield return Make(CandidateKind.Aid, move, cost, new Dictionary<string, int>());
            }
        }

        private static IEnumerable<Candidate> ProxyMoves(WarContext world, double costScale)
        {
            ProxyRules proxy = world.Rules.Proxy;
            if (!proxy.IsActive)
            {
                yield break;
            }

            Front? own = world.Book.FrontOf(world.SelfId);
            double cost = proxy.Cost * costScale;
            foreach (string targetId in world.ProxyTargets.Where(id => id != world.SelfId && own?.Involves(id) != true))
            {
                var move = new WarMove(WarMoveKind.ProxySupply, targetId, PeaceTerms.StatusQuo);
                yield return Make(CandidateKind.Aid, move, cost, new Dictionary<string, int>());
            }
        }
    }
}
