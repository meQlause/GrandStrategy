namespace GS.Research
{
    public sealed class TechEffect
    {
        public TechEffect(string channelId, double points, int axis)
        {
            ChannelId = channelId;
            Points = points;
            Axis = axis;
        }

        public string ChannelId { get; }

        public double Points { get; }

        public int Axis { get; }
    }
}
