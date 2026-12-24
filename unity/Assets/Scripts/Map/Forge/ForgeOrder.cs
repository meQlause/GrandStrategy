using System.Collections.Generic;
using GS.Shapes;

namespace GS.Unity.Map
{
    internal sealed class ForgeOrder
    {
        private readonly Dictionary<string, float> _inputs = new Dictionary<string, float>();

        public ForgeOrder(ForgeBook book, ForgeKind kind, NationDesign nation, float age)
        {
            Book = book;
            Kind = kind;
            Seed = kind.IsMilitary ? nation.Seed : 1;
            _inputs["gen"] = age;
            _inputs["facet"] = nation.Facet;
            foreach (KeyValuePair<string, float> trait in nation.Traits)
            {
                _inputs[trait.Key] = kind.IsMilitary ? trait.Value : 0f;
            }
        }

        public ForgeBook Book { get; }
        public ForgeKind Kind { get; }
        public int Seed { get; }
        public IReadOnlyDictionary<string, float> Inputs => _inputs;
    }
}
