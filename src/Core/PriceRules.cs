namespace GS.Core
{
    public sealed class PriceRules
    {
        public PriceRules(WorldPriceRule world, ScarcityRule local, double spikeThreshold)
        {
            World = world;
            Local = local;
            SpikeThreshold = spikeThreshold;
        }

        public WorldPriceRule World { get; }

        public ScarcityRule Local { get; }

        public double SpikeThreshold { get; }
    }
}
