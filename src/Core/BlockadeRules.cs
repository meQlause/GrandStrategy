using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Core
{
    public sealed class BlockadeRules
    {
        public BlockadeRules(double maxAccessLoss, Amounts focusExposure)
        {
            MaxAccessLoss = maxAccessLoss;
            FocusExposure = focusExposure;
        }

        public double MaxAccessLoss { get; }

        public Amounts FocusExposure { get; }
    }
}
