namespace GS.Research
{
    public sealed class MilitaryEffect
    {
        public MilitaryEffect(string branchId, string axis, double scale)
        {
            BranchId = branchId;
            Axis = axis;
            Scale = scale;
        }

        public string BranchId { get; }

        public string Axis { get; }

        public double Scale { get; }
    }
}
