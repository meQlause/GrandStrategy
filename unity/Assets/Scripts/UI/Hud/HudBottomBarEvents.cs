using System;

namespace GS.Unity.UI
{
    internal sealed class HudBottomBarEvents
    {
        public Action<int> Pick { get; set; }

        public Action Toggle { get; set; }

        public Action<int> Shift { get; set; }

        public Action Levers { get; set; }

        public Action Compare { get; set; }
    }
}
