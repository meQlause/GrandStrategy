using System.Collections.Generic;

namespace GS.Core
{
    public sealed class MigrationRules
    {
        public MigrationRules(MigrationStocks stocks, MigrationPush push, MigrationPull pull, MigrationTable table)
        {
            Stocks = stocks;
            Push = push;
            Pull = pull;
            Table = table;
        }

        public static MigrationRules None { get; } = NewNone();

        public MigrationStocks Stocks { get; }

        public MigrationPush Push { get; }

        public MigrationPull Pull { get; }

        public MigrationTable Table { get; }

        public bool IsActive => Table.Levels.Count > 0;

        private static MigrationRules NewNone()
        {
            var stocks = new MigrationStocks(string.Empty, string.Empty, 1.0, 1.0);
            var push = new MigrationPush(new List<PushFactor>(), 0.0, 1.0);
            var pull = new MigrationPull(new Dictionary<string, double>());
            return new MigrationRules(stocks, push, pull, new MigrationTable(new List<MigrationLevel>(), 1.0));
        }
    }
}
