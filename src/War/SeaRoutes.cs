using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using RouteList = System.Collections.Generic.IReadOnlyList<GS.War.SeaRoute>;
using ZonePorts = System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<string>>;
using ZoneSet = System.Collections.Generic.IReadOnlyCollection<string>;

namespace GS.War
{
    public static class SeaRoutes
    {
        public static RouteList Between(TerritoryMap map, NavalRules naval, string originId, string targetId)
        {
            TerritoryMap world = map ?? throw new ArgumentNullException(nameof(map));
            NavalRules rules = naval ?? throw new ArgumentNullException(nameof(naval));
            if (rules.Zones.Count == 0)
            {
                return Array.Empty<SeaRoute>();
            }

            ZonePorts origins = PortsByZone(world, rules.Zones, originId);
            return origins.Count == 0 ? Array.Empty<SeaRoute>() : BuildRoutes(world, origins, targetId);
        }

        private static ZonePorts PortsByZone(TerritoryMap world, ZoneSet zones, string holderId)
        {
            var ports = new ZonePorts();
            foreach (string provinceId in world.HeldBy(holderId))
            {
                foreach (string zone in world.Province(provinceId).Traits.SeaZones.Where(zones.Contains))
                {
                    AddPort(ports, zone, provinceId);
                }
            }

            return ports;
        }

        private static void AddPort(ZonePorts ports, string zone, string provinceId)
        {
            if (!ports.TryGetValue(zone, out List<string>? list))
            {
                list = new List<string>();
                ports[zone] = list;
            }

            list.Add(provinceId);
        }

        private static List<SeaRoute> BuildRoutes(TerritoryMap world, ZonePorts origins, string targetId)
        {
            var routes = new List<SeaRoute>();
            foreach (string zone in origins.Keys.OrderBy(id => id, StringComparer.Ordinal))
            {
                var targets = world
                    .CoastalIn(zone)
                    .Where(id => world.Controller(id) == targetId)
                    .OrderBy(id => id, StringComparer.Ordinal)
                    .ToList();
                if (targets.Count > 0)
                {
                    List<string> sources = origins[zone];
                    sources.Sort(StringComparer.Ordinal);
                    routes.Add(new SeaRoute(zone, sources, targets));
                }
            }

            return routes;
        }
    }
}
