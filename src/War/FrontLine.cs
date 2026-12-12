using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Ids = System.Collections.Generic.IReadOnlyList<string>;

namespace GS.War
{
    public static class FrontLine
    {
        public static Ids Border(TerritoryMap map, string holderId, string enemyId)
        {
            TerritoryMap world = map ?? throw new ArgumentNullException(nameof(map));
            return world
                .HeldBy(holderId)
                .Where(id => world.Province(id).NeighbourIds.Any(next => world.Controller(next) == enemyId))
                .ToList();
        }

        public static Ids Coastal(TerritoryMap map, NavalRules naval, string holderId, string enemyId)
        {
            TerritoryMap world = map ?? throw new ArgumentNullException(nameof(map));
            NavalRules rules = naval ?? throw new ArgumentNullException(nameof(naval));
            return SeaRoutes
                .Between(world, rules, enemyId, holderId)
                .SelectMany(route => route.TargetPorts)
                .Distinct()
                .OrderBy(id => id, StringComparer.Ordinal)
                .ToList();
        }

        public static double Defence(TerritoryMap map, BattleRules rules, IEnumerable<string> border)
        {
            TerritoryMap world = map ?? throw new ArgumentNullException(nameof(map));
            BattleRules battle = rules ?? throw new ArgumentNullException(nameof(rules));
            var ids = (border ?? throw new ArgumentNullException(nameof(border))).ToList();
            return ids.Count == 0 ? 0.0 : ids.Average(id => battle.Defence(world.Province(id).Terrain));
        }

        public static string? Target(TerritoryMap map, BattleRules rules, IEnumerable<string> border)
        {
            TerritoryMap world = map ?? throw new ArgumentNullException(nameof(map));
            BattleRules battle = rules ?? throw new ArgumentNullException(nameof(rules));
            return (border ?? throw new ArgumentNullException(nameof(border)))
                .OrderBy(id => battle.Defence(world.Province(id).Terrain))
                .ThenByDescending(id => world.Province(id).ResourceShare)
                .ThenBy(id => id, StringComparer.Ordinal)
                .FirstOrDefault();
        }
    }
}
