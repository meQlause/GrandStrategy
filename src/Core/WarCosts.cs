namespace GS.Core
{
    public sealed class WarCosts
    {
        public WarCosts(double declareCost, int declareStep, double peaceCost)
        {
            DeclareCost = declareCost;
            DeclareStep = declareStep;
            PeaceCost = peaceCost;
        }

        public double DeclareCost { get; }

        public int DeclareStep { get; }

        public double PeaceCost { get; }
    }
}
