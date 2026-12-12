using System.Collections.Generic;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Core
{
    public sealed class LeaderTrait
    {
        public const string SourcePrefix = "leader-";

        public LeaderTrait(string id, IReadOnlyList<Modifier> modifiers, double delayScale, Amounts bias)
        {
            TraitId = id;
            Modifiers = modifiers;
            DelayScale = delayScale;
            Bias = bias;
        }

        public string TraitId { get; }

        public string Source => SourcePrefix + TraitId;

        public IReadOnlyList<Modifier> Modifiers { get; }

        public double DelayScale { get; }

        public Amounts Bias { get; }
    }
}
