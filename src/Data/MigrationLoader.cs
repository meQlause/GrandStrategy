using System;
using System.Collections.Generic;
using System.IO;
using GS.Core;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class MigrationLoader
    {
        private static readonly string[] PushKeys =
        {
            SocietyKeys.LivingStandard,
            SocietyKeys.Stability,
            SocietyKeys.Jobs,
        };

        public static MigrationRules Load(JToken? root, ISet<string> stockIds)
        {
            if (root == null)
            {
                return MigrationRules.None;
            }

            MigrationStocks stocks = LoadStocks(root, stockIds);
            return new MigrationRules(stocks, LoadPush(root), LoadPull(root), LoadTable(root));
        }

        public static void Check(MigrationRules rules, LeverRange? range)
        {
            bool isAligned = range != null && range.Levels.Count == rules.Table.Levels.Count;
            if (rules.IsActive && !isAligned)
            {
                throw new InvalidDataException("immigration lever needs one level per migration table row");
            }
        }

        private static MigrationStocks LoadStocks(JToken root, ISet<string> stockIds)
        {
            JToken section = root["stocks"] ?? throw new InvalidDataException("migration needs 'stocks'");
            string pool = ContentCheck.Text(section, "pool", "migration stocks");
            string education = ContentCheck.Text(section, "education", "migration stocks");
            ContentCheck.Known(stockIds, pool, "migration stocks");
            ContentCheck.Known(stockIds, education, "migration stocks");
            double half = ContentCheck.Positive(section, "half", "migration stocks");
            return new MigrationStocks(pool, education, half, ContentCheck.Positive(section, "tolerance", "migration"));
        }

        private static MigrationPush LoadPush(JToken root)
        {
            JToken section = root["push"] ?? throw new InvalidDataException("migration needs 'push'");
            var factors = new List<PushFactor>();
            foreach (JToken item in ContentCheck.Items(section, "factors"))
            {
                string key = ContentCheck.Text(item, "key", "push factor");
                ContentCheck.Known(new HashSet<string>(PushKeys), key, "push factor");
                double threshold = ContentCheck.Positive(item, "threshold", "push factor '" + key + "'");
                double floor = ContentCheck.Number(item, "floor", "push factor '" + key + "'");
                if (floor >= threshold)
                {
                    throw new InvalidDataException("push factor '" + key + "' needs floor below threshold");
                }

                double weight = ContentCheck.Positive(item, "weight", "push factor '" + key + "'");
                factors.Add(new PushFactor(key, new GradedBand(threshold, floor), weight));
            }

            double rate = ContentCheck.Rate(section, "maxRate", "push");
            return new MigrationPush(factors, rate, ContentCheck.Positive(section, "refugeeFactor", "push"));
        }

        private static MigrationPull LoadPull(JToken root)
        {
            var known = new HashSet<string>(PushKeys) { ActorKeys.Relation, MigrationKeys.Distance };
            var weights = ContentCheck.Amounts(root["pull"] ?? new JObject(), "weights", known, false);
            return new MigrationPull(weights);
        }

        private static MigrationTable LoadTable(JToken root)
        {
            var levels = new List<MigrationLevel>();
            foreach (JToken item in ContentCheck.Items(root, "levels"))
            {
                string name = ContentCheck.Text(item, "name", "migration level");
                double cap = ContentCheck.Rate(item, "cap", "migration level '" + name + "'");
                double bias = ContentCheck.Number(item, "selectivity", "migration level '" + name + "'");
                levels.Add(new MigrationLevel(name, cap, Math.Max(0.0, bias)));
            }

            return new MigrationTable(levels, ContentCheck.Rate(root, "notableShare", "migration"));
        }
    }
}
