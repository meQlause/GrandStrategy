using System.Collections.Generic;

namespace GS.Sim
{
    public sealed class FocusOption
    {
        internal FocusOption(string focusId, IReadOnlyDictionary<string, double> production)
        {
            FocusId = focusId;
            Production = production;
        }

        public string FocusId { get; }

        public IReadOnlyDictionary<string, double> Production { get; }
    }
}
