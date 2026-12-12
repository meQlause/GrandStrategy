using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Data
{
    public sealed class ProvinceFocusPackage
    {
        public ProvinceFocusPackage(string id, FocusAffinity affinity, Amounts production, Amounts vulnerability)
        {
            FocusId = id;
            Affinity = affinity;
            Production = production;
            Vulnerability = vulnerability;
        }

        public string FocusId { get; }

        public FocusAffinity Affinity { get; }

        public Amounts Production { get; }

        public Amounts Vulnerability { get; }
    }
}
