namespace GS.Core
{
    public sealed class AiAutomationTier
    {
        public AiAutomationTier(double outputBonus, double laborCut, double researchBoost)
        {
            OutputBonus = outputBonus;
            LaborCut = laborCut;
            ResearchBoost = researchBoost;
        }

        public double OutputBonus { get; }

        public double LaborCut { get; }

        public double ResearchBoost { get; }
    }
}
