namespace GS.Sim
{
    public sealed class AiReading
    {
        public AiReading(int aiLevel, double automationLevel, string programLevel, string ubiLevel)
        {
            AiLevel = aiLevel;
            AutomationLevel = automationLevel;
            ProgramLevel = programLevel;
            UbiLevel = ubiLevel;
        }

        public static AiReading Empty { get; } = new AiReading(0, 0.0, string.Empty, string.Empty);

        public int AiLevel { get; }

        public double AutomationLevel { get; }

        public string ProgramLevel { get; }

        public string UbiLevel { get; }
    }
}
