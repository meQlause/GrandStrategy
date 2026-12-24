using System.Collections.Generic;

namespace GS.Research
{
    public sealed class TechBranch
    {
        public TechBranch(string id, string name, IReadOnlyList<TechLane> lanes)
        {
            BranchId = id;
            Name = name;
            Lanes = lanes;
        }

        public string BranchId { get; }

        public string Name { get; }

        public IReadOnlyList<TechLane> Lanes { get; }

        public string ShortName { get; set; } = string.Empty;

        public double OpensAt { get; set; }

        public int LaneIndex(string laneId)
        {
            for (int index = 0; index < Lanes.Count; index++)
            {
                if (Lanes[index].LaneId == laneId)
                {
                    return index;
                }
            }

            return -1;
        }
    }
}
