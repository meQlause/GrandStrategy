using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Data;
using GS.War;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Sim
{
    internal static class MissileTargets
    {
        public static string? Select(WarField field, string attackerId, string defenderId, double reach)
        {
            MissileRules missiles = field.Rules.Combat.Field.Missiles;
            var query = new StrikeQuery(attackerId, defenderId, reach, missiles.ReachScale);
            return Select(field, query, missiles.Damage);
        }

        public static string? Select(WarField field, StrikeQuery query, Amounts damage)
        {
            int maxHops = 1 + (int)Math.Floor(query.Reach * query.ReachScale);
            IEnumerable<string> candidates = Reachable(field, query.AttackerId, query.DefenderId, maxHops);
            return candidates
                .OrderByDescending(id => Score(field, damage, id))
                .ThenBy(id => id, StringComparer.Ordinal)
                .FirstOrDefault();
        }

        private static List<string> Reachable(WarField field, string attackerId, string defenderId, int maxHops)
        {
            TerritoryMap map = field.Map;
            var seeds = FrontLine.Border(map, defenderId, attackerId).ToList();
            if (seeds.Count == 0)
            {
                seeds = FrontLine.Coastal(map, field.Rules.Combat.Field.Naval, defenderId, attackerId).ToList();
            }

            var walk = new ReachWalk(map, defenderId, maxHops);
            return walk.Collect(seeds);
        }

        private static double Score(WarField field, Amounts damage, string provinceId)
        {
            Province province = field.Map.Province(provinceId);
            ProvinceFocusPackage? package = FocusOf(field, provinceId);
            double weight = damage.Sum(item => item.Value * Vulnerability(package, item.Key));
            return province.ResourceShare * weight * field.Damage.Health(provinceId);
        }

        private static ProvinceFocusPackage? FocusOf(WarField field, string provinceId)
        {
            string? focusId = field.FocusReader?.Invoke(provinceId);
            return focusId == null ? null : field.Focus?.Packages.FirstOrDefault(item => item.FocusId == focusId);
        }

        private static double Vulnerability(ProvinceFocusPackage? package, string damageId)
        {
            return package == null ? 1.0 : package.Vulnerability.GetValueOrDefault(damageId, 1.0);
        }

        private sealed class ReachWalk
        {
            private readonly TerritoryMap _map;
            private readonly string _defenderId;
            private readonly int _maxHops;
            private readonly Dictionary<string, int> _distances = new Dictionary<string, int>();
            private readonly Queue<string> _queue = new Queue<string>();

            public ReachWalk(TerritoryMap map, string defenderId, int maxHops)
            {
                _map = map;
                _defenderId = defenderId;
                _maxHops = maxHops;
            }

            public List<string> Collect(List<string> seeds)
            {
                foreach (string id in seeds)
                {
                    Mark(id, 1);
                }

                while (_queue.Count > 0)
                {
                    Step(_queue.Dequeue());
                }

                return _distances.Keys.ToList();
            }

            private void Step(string current)
            {
                int nextHop = _distances[current] + 1;
                if (nextHop > _maxHops)
                {
                    return;
                }

                var neighbours = _map.Province(current).NeighbourIds.Where(id => _map.Controller(id) == _defenderId);
                foreach (string neighbour in neighbours)
                {
                    Mark(neighbour, nextHop);
                }
            }

            private void Mark(string provinceId, int hop)
            {
                if (!_distances.ContainsKey(provinceId))
                {
                    _distances[provinceId] = hop;
                    _queue.Enqueue(provinceId);
                }
            }
        }
    }
}
