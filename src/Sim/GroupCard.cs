namespace GS.Sim
{
    public sealed class GroupCard
    {
        internal GroupCard(string groupId, double size, double power, double satisfaction)
        {
            GroupId = groupId;
            Size = size;
            Power = power;
            Satisfaction = satisfaction;
        }

        public string GroupId { get; }

        public double Size { get; }

        public double Power { get; }

        public double Satisfaction { get; }
    }
}
