using System.Collections.Generic;

namespace GS.Research
{
    public sealed class TechRules
    {
        public TechRules(TechPace pace, TechFuture future, TechFocusRules focus, IReadOnlyList<TechChannel> channels)
        {
            Pace = pace;
            Future = future;
            Focus = focus;
            Channels = channels;
        }

        public TechPace Pace { get; }

        public TechFuture Future { get; }

        public TechFocusRules Focus { get; }

        public IReadOnlyList<TechChannel> Channels { get; }

        public IReadOnlyDictionary<string, IReadOnlyList<TechLineStep>> Lines { get; set; } =
            new Dictionary<string, IReadOnlyList<TechLineStep>>();
    }
}
