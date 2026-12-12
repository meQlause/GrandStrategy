using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Core
{
    public sealed class GroupDefinition
    {
        public GroupDefinition(string id, Amounts needWeights, PowerEnds power, Aspiration aspiration)
        {
            GroupId = id;
            NeedWeights = needWeights;
            Power = power;
            InitialAspiration = aspiration;
        }

        public string GroupId { get; }

        public Amounts NeedWeights { get; }

        public PowerEnds Power { get; }

        public Aspiration InitialAspiration { get; }
    }
}
