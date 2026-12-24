namespace GS.Research
{
    public sealed class TechStart
    {
        public TechStart(double income, string groupId)
        {
            Income = income;
            GroupId = groupId;
        }

        public double Income { get; }

        public string GroupId { get; }
    }
}
