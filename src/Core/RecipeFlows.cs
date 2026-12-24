using System.Collections.Generic;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;
using Entries = System.Collections.Generic.IReadOnlyList<System.Collections.Generic.KeyValuePair<string, double>>;

namespace GS.Core
{
    public sealed class RecipeFlows
    {
        public RecipeFlows(Amounts inputs, Amounts outputs, Amounts requirements)
        {
            Inputs = inputs;
            Outputs = outputs;
            Requirements = requirements;
            InputList = List(inputs);
            OutputList = List(outputs);
            RequirementList = List(requirements);
        }

        public Amounts Inputs { get; }

        public Amounts Outputs { get; }

        public Amounts Requirements { get; }

        public Entries InputList { get; }

        public Entries OutputList { get; }

        public Entries RequirementList { get; }

        private static List<KeyValuePair<string, double>> List(Amounts amounts) =>
            new List<KeyValuePair<string, double>>(amounts);
    }
}
