namespace GS.Events
{
    public sealed class EventDraw
    {
        public EventDraw(string label, double magnitude, long tick)
        {
            Label = label;
            Magnitude = magnitude;
            Tick = tick;
        }

        public string Label { get; }

        public double Magnitude { get; }

        public long Tick { get; }
    }
}
