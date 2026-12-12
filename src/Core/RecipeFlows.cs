using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Core
{
    public sealed class RecipeFlows
    {
        public RecipeFlows(Amounts inputs, Amounts outputs, Amounts requirements)
        {
            Inputs = inputs;
            Outputs = outputs;
            Requirements = requirements;
        }

        public Amounts Inputs { get; }

        public Amounts Outputs { get; }

        public Amounts Requirements { get; }
    }
}
