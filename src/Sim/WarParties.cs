using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;

namespace GS.Sim
{
    internal static class WarParties
    {
        public static HashSet<string> For(ModelSet models, string selfId, PolicyEdit edit)
        {
            var needed = new HashSet<string> { selfId };
            AddEnemy(models, needed, selfId);
            if (edit.War?.TargetId is string targetId)
            {
                needed.Add(targetId);
                AddEnemy(models, needed, targetId);
            }

            AddDiplomacy(models, needed, edit.Diplomacy);
            AddDefenseAllies(models, needed, edit.War?.TargetId);
            AddOccupied(models.War.Map, needed);
            AddHomeCountries(models.War.Map, needed);
            return needed;
        }

        private static void AddEnemy(ModelSet models, HashSet<string> needed, string countryId)
        {
            string? enemy = models.War.Book.FrontOf(countryId)?.Other(countryId);
            if (enemy != null)
            {
                needed.Add(enemy);
            }
        }

        private static void AddDiplomacy(ModelSet models, HashSet<string> needed, DiplomacyMove? move)
        {
            if (move == null)
            {
                return;
            }

            if (models.ById.ContainsKey(move.TargetId) && models.IsLive(move.TargetId))
            {
                needed.Add(move.TargetId);
            }

            Organization? org = models.Diplomacy.Book.Organizations.Find(move.TargetId);
            if (org != null)
            {
                needed.UnionWith(org.Members.Where(models.IsLive));
            }
        }

        private static void AddOccupied(TerritoryMap map, HashSet<string> needed)
        {
            var linked = map
                .Moved.Where(map.IsOccupied)
                .Where(id => needed.Contains(map.Owner(id)) || needed.Contains(map.Controller(id)))
                .ToList();
            foreach (string provinceId in linked)
            {
                needed.Add(map.Owner(provinceId));
                needed.Add(map.Controller(provinceId));
            }
        }

        private static void AddHomeCountries(TerritoryMap map, HashSet<string> needed)
        {
            var pending = new Queue<string>(needed);
            while (pending.Count > 0)
            {
                string countryId = pending.Dequeue();
                foreach (string provinceId in map.HeldBy(countryId))
                {
                    string homeId = map.Home(provinceId);
                    if (homeId != countryId && needed.Add(homeId))
                    {
                        pending.Enqueue(homeId);
                    }
                }
            }
        }

        private static void AddDefenseAllies(ModelSet models, HashSet<string> needed, string? warTargetId)
        {
            DiplomacyBook book = models.Diplomacy.Book;
            if (!book.Rules.IsActive && !book.Organizations.Rules.IsActive)
            {
                return;
            }

            List<string> active = needed.Where(id => models.War.Book.FrontOf(id) != null || id == warTargetId).ToList();
            foreach (string partyId in active)
            {
                needed.UnionWith(book.AlliesOf(partyId).Where(models.IsLive));
                IEnumerable<Organization> defense = book
                    .Organizations.ForCountry(partyId)
                    .Where(org => book.Organizations.Rules.TypeOf(org.TypeId)?.SharedDefense == true);
                foreach (Organization org in defense)
                {
                    needed.UnionWith(org.Members.Where(models.IsLive));
                }
            }
        }
    }
}
