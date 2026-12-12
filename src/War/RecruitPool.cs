namespace GS.War
{
    public sealed class RecruitPool
    {
        public RecruitPool(string populationId, double healthyShare)
        {
            PopulationId = populationId;
            HealthyShare = healthyShare;
        }

        public string PopulationId { get; }

        public double HealthyShare { get; }
    }
}
