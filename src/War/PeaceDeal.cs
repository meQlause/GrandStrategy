using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Countries = System.Collections.Generic.IReadOnlyDictionary<string, GS.Core.Country>;

namespace GS.War
{
    public static class PeaceDeal
    {
        public static IReadOnlyList<ProvinceChange> Settle(TerritoryMap map, Countries countries, PeaceSettlement deal)
        {
            TerritoryMap world = map ?? throw new ArgumentNullException(nameof(map));
            PeaceSettlement terms = deal ?? throw new ArgumentNullException(nameof(deal));
            var held = world.Gains(terms.SideA, terms.SideB).Concat(world.Gains(terms.SideB, terms.SideA)).ToList();
            var changes = new List<ProvinceChange>();
            foreach (string id in held)
            {
                if (terms.Terms == PeaceTerms.KeepOccupied)
                {
                    changes.Add(new ProvinceChange(id, world.Owner(id), world.Controller(id)));
                    Annexation.Transfer(world, countries, id, terms.Rules);
                }
                else
                {
                    world.Restore(id);
                }
            }

            return changes;
        }
    }
}
