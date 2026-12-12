using System.Collections.Generic;

namespace GS.Core
{
    public sealed class MigrationTable
    {
        public MigrationTable(IReadOnlyList<MigrationLevel> levels, double notableShare)
        {
            Levels = levels;
            NotableShare = notableShare;
        }

        public IReadOnlyList<MigrationLevel> Levels { get; }

        public double NotableShare { get; }

        public MigrationLevel Level(int index)
        {
            return Levels[System.Math.Min(System.Math.Max(0, index), Levels.Count - 1)];
        }
    }
}
