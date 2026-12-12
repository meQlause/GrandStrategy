using System.Collections.Generic;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Core
{
    public sealed class NuclearStrikeRule
    {
        public NuclearStrikeRule(NuclearThreatRule costs, NuclearPayload payload, Amounts damage, string falloutStockId)
        {
            Costs = costs;
            Payload = payload;
            Damage = damage;
            FalloutStockId = falloutStockId;
        }

        public static NuclearStrikeRule None { get; } = Empty();

        public NuclearThreatRule Costs { get; }

        public NuclearPayload Payload { get; }

        public Amounts Damage { get; }

        public string FalloutStockId { get; }

        private static NuclearStrikeRule Empty()
        {
            var empty = new Dictionary<string, double>();
            return new NuclearStrikeRule(NuclearThreatRule.None, NuclearPayload.None, empty, string.Empty);
        }
    }
}
