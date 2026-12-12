namespace GS.Society
{
    public sealed class Contribution
    {
        public Contribution(string groupId, string needId, double delta)
        {
            GroupId = groupId;
            NeedId = needId;
            Delta = delta;
        }

        public string GroupId { get; }

        public string NeedId { get; }

        public double Delta { get; }
    }
}
