using System.Globalization;
using System.Linq;
using GS.Core;
using GS.Data;
using GS.War;
using Ledger = GS.Core.StockLedger;
using Provinces = System.Collections.Generic.IReadOnlyList<string>;

namespace GS.Sim
{
    internal static class SecessionNaming
    {
        public static string NextId(ModelSet models, StreamKey key, SecessionRules rules)
        {
            SeededRandom random = SeededRandom.Split(key.Seed, key.Year, key.Index);
            string prefix = rules.Prefixes[(int)(random.NextBits() % (ulong)rules.Prefixes.Count)];
            string suffix = rules.Suffixes[(int)(random.NextBits() % (ulong)rules.Suffixes.Count)];
            string baseName = prefix + suffix;
            if (!models.ById.ContainsKey(baseName))
            {
                return baseName;
            }

            int index = 2;
            while (models.ById.ContainsKey(baseName + "_" + index.ToString(CultureInfo.InvariantCulture)))
            {
                index++;
            }

            return baseName + "_" + index.ToString(CultureInfo.InvariantCulture);
        }

        public static string RevivedLine(int year, string childId, string parentId, Provinces provinces)
        {
            string stamp = year.ToString(CultureInfo.InvariantCulture);
            return stamp + " separatisme: " + childId + " merdeka kembali dari " + parentId + Tail(provinces);
        }

        public static string SpawnedLine(int year, string childId, string parentId, Provinces provinces)
        {
            string stamp = year.ToString(CultureInfo.InvariantCulture);
            return stamp
                + " separatisme: negara baru "
                + childId
                + " memisahkan diri dari "
                + parentId
                + Tail(provinces);
        }

        public static Ledger TransferStocks(Ledger source, double fraction, SecessionRules rules, Ledger? target)
        {
            Ledger destination = target ?? new Ledger();
            foreach (string stockId in rules.TransferStocks)
            {
                destination.Add(stockId, source.Remove(stockId, source.Get(stockId) * fraction));
            }

            return destination;
        }

        public static void ClearStocks(Ledger ledger, SecessionRules rules)
        {
            foreach (string stockId in rules.TransferStocks)
            {
                ledger.Clear(stockId);
            }
        }

        public static void ResetRevived(ModelSet models, string homeId, string parentId, int truceUntil)
        {
            models.Finance.ResetForRevival(homeId);
            models.Runner.Register(models.ById[homeId]);
            models.War.Book.MarkTruce(homeId, parentId, truceUntil);
        }

        public static double PopShare(ModelSet models, string parentId, Provinces provinces)
        {
            var owned = models.War.Map.OwnedBy(parentId).ToList();
            double total = owned.Sum(id => People(models, id));
            double part = provinces.Sum(id => People(models, id));
            return total > 0.0 ? part / total : (double)provinces.Count / owned.Count;
        }

        public static void PenalizeRelations(RelationBook relations, string firstId, string secondId, double penalty)
        {
            relations.Nudge(firstId, secondId, new RelationCause(RelationKinds.Separatism, secondId, penalty));
            relations.Nudge(secondId, firstId, new RelationCause(RelationKinds.Separatism, firstId, penalty));
        }

        private static double People(ModelSet models, string provinceId)
        {
            TerritoryMap map = models.War.Map;
            double share = models.Focus?.Life.Share(provinceId) ?? map.Province(provinceId).PopulationShare;
            return share * HomeScale.Weight(map, models.ById, provinceId);
        }

        private static string Tail(Provinces provinces)
        {
            return " (provinsi: " + string.Join(", ", provinces) + ")";
        }
    }
}
