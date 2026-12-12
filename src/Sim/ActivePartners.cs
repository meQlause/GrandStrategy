using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using IdSet = System.Collections.Generic.HashSet<string>;
using Zones = System.Collections.Generic.IReadOnlyCollection<string>;

namespace GS.Sim
{
    internal static class ActivePartners
    {
        public static HashSet<string> For(ModelSet models, string countryId)
        {
            var ids = new HashSet<string> { countryId };
            TerritoryMap map = models.War.Map;
            Zones zones = models.War.Rules.Combat.Field.Naval.Zones;
            HashSet<string> heldZones = AddLandAndZones(map, zones, countryId, ids);
            ScaleRules scale = models.Content.World.Politics.Actors.Scoring.Forecast.Scale;
            ids.UnionWith(models.Trade.TopPartners(countryId, scale.ActiveTrade));
            Front? front = models.War.Book.FrontOf(countryId);
            if (front != null)
            {
                ids.Add(front.Other(countryId));
            }

            AddCoastal(models, countryId, heldZones, ids);
            ids.RemoveWhere(id => !models.IsLive(id));
            return ids;
        }

        private static IdSet AddLandAndZones(TerritoryMap map, Zones zones, string countryId, IdSet ids)
        {
            var heldZones = new HashSet<string>();
            foreach (string provinceId in map.HeldBy(countryId))
            {
                Province province = map.Province(provinceId);
                foreach (string neighbourId in province.NeighbourIds)
                {
                    ids.Add(map.Owner(neighbourId));
                    ids.Add(map.Controller(neighbourId));
                }

                if (province.Traits.SeaZone != null && zones.Contains(province.Traits.SeaZone))
                {
                    heldZones.Add(province.Traits.SeaZone);
                }
            }

            return heldZones;
        }

        private static void AddCoastal(ModelSet models, string selfId, Zones zones, HashSet<string> ids)
        {
            int limit = models.Content.World.Politics.Actors.Scoring.Forecast.Scale.ActiveCoastal;
            if (zones.Count == 0 || limit <= 0)
            {
                return;
            }

            TerritoryMap map = models.War.Map;
            var candidates = new HashSet<string>();
            foreach (string coastalId in zones.SelectMany(map.CoastalIn))
            {
                candidates.Add(map.Owner(coastalId));
                candidates.Add(map.Controller(coastalId));
            }

            var picked = candidates
                .Where(id => !ids.Contains(id) && models.IsLive(id))
                .OrderBy(id => models.Trade.Relations.Mean(selfId, id))
                .ThenBy(id => id, StringComparer.Ordinal)
                .Take(limit);
            ids.UnionWith(picked);
        }
    }
}
