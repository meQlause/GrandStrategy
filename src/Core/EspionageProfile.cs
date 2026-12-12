namespace GS.Core
{
    public sealed class EspionageProfile
    {
        public EspionageProfile(double researchScore, double aiLevel, double bureaucracy)
        {
            ResearchScore = researchScore;
            AiLevel = aiLevel;
            Bureaucracy = bureaucracy;
        }

        public double ResearchScore { get; }

        public double AiLevel { get; }

        public double Bureaucracy { get; }
    }
}
