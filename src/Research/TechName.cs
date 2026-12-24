namespace GS.Research
{
    public sealed class TechName
    {
        public TechName(string id, string name, bool isRisky)
        {
            TechId = id;
            Name = name;
            IsRisky = isRisky;
        }

        public string TechId { get; }

        public string Name { get; }

        public bool IsRisky { get; }
    }
}
