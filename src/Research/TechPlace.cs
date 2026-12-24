namespace GS.Research
{
    public sealed class TechPlace
    {
        public TechPlace(string branchId, string laneId)
        {
            BranchId = branchId;
            LaneId = laneId;
        }

        public string BranchId { get; }

        public string LaneId { get; }
    }
}
