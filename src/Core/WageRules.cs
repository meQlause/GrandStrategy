using System.Collections.Generic;
using System.Linq;

namespace GS.Core
{
    public sealed class WageRules
    {
        public WageRules(IReadOnlyDictionary<string, double> exposure)
        {
            Exposure = exposure;
            Keys = exposure.ToDictionary(item => item.Key, item => ProgramKeys.GroupStandard + item.Key);
        }

        public static WageRules None { get; } = new WageRules(new Dictionary<string, double>());

        public IReadOnlyDictionary<string, double> Exposure { get; }

        public IReadOnlyDictionary<string, string> Keys { get; }
    }
}
