using System;

namespace GS.Unity.UI
{
    internal sealed class HudTopBarEvents
    {
        public Action<int> Advance { get; set; }

        public Action<HudIndicatorDef> Tapped { get; set; }

        public Action<HudIndicatorDef> Held { get; set; }

        public Action OpenMore { get; set; }
    }
}
