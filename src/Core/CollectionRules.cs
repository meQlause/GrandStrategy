namespace GS.Core
{
    public sealed class CollectionRules
    {
        public CollectionRules(string schoolingStockId, double half, double exposure, double avoidance)
        {
            SchoolingStockId = schoolingStockId;
            Half = half;
            Exposure = exposure;
            Avoidance = avoidance;
        }

        public string SchoolingStockId { get; }

        public double Half { get; }

        public double Exposure { get; }

        public double Avoidance { get; }
    }
}
