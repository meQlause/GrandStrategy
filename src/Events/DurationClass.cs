namespace GS.Events
{
    public sealed class DurationClass
    {
        public DurationClass(string id, DurationShape shape, long ticks)
        {
            DurationId = id;
            Shape = shape;
            Ticks = ticks;
        }

        public string DurationId { get; }

        public DurationShape Shape { get; }

        public long Ticks { get; }
    }
}
