namespace GS.Core
{
    public sealed class DirectionDriftRules
    {
        public DirectionDriftRules(double libertyRate, double automationRate, double threshold, double instabilityRate)
        {
            LibertyRate = libertyRate;
            AutomationRate = automationRate;
            StabilityThreshold = threshold;
            InstabilityRate = instabilityRate;
        }

        public static DirectionDriftRules None { get; } = new DirectionDriftRules(0.0, 0.0, 0.0, 0.0);

        public bool IsActive => LibertyRate > 0.0 || AutomationRate > 0.0 || InstabilityRate > 0.0;

        public double LibertyRate { get; }

        public double AutomationRate { get; }

        public double StabilityThreshold { get; }

        public double InstabilityRate { get; }

        public string MilitaryGroupId { get; private set; } = string.Empty;

        public DirectionDriftRules WithMilitaryGroup(string groupId)
        {
            return new DirectionDriftRules(LibertyRate, AutomationRate, StabilityThreshold, InstabilityRate)
            {
                MilitaryGroupId = groupId,
            };
        }
    }
}
