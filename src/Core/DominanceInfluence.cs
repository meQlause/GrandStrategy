namespace GS.Core
{
    public sealed class DominanceInfluence
    {
        public DominanceInfluence(string reputationStock, double reputationHalf, double repWeight, double relWeight)
        {
            ReputationStock = reputationStock;
            ReputationHalf = reputationHalf;
            ReputationWeight = repWeight;
            RelationWeight = relWeight;
        }

        public string ReputationStock { get; }

        public double ReputationHalf { get; }

        public double ReputationWeight { get; }

        public double RelationWeight { get; }
    }
}
