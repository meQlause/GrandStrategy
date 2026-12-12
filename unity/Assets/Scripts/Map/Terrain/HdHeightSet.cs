using System.Collections.Generic;

namespace GS.Unity.Map
{
    public sealed class HdHeightSet
    {
        private readonly Dictionary<int, HdHeightGrid> _grids = new Dictionary<int, HdHeightGrid>();

        public void Add(HdHeightGrid grid)
        {
            _grids[grid.Level] = grid;
        }

        public bool Has(int level)
        {
            return _grids.ContainsKey(level);
        }

        public HdHeightGrid Get(int level)
        {
            return _grids[level];
        }
    }
}
