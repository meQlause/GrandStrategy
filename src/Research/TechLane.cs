namespace GS.Research
{
    public sealed class TechLane
    {
        public TechLane(string id, string name)
        {
            LaneId = id;
            Name = name;
        }

        public string LaneId { get; }

        public string Name { get; }
    }
}
