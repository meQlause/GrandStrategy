using System;
using GS.Unity.Map;
using GS.Unity.Sim;

namespace GS.Unity.UI
{
    internal sealed class HudScreensSetup
    {
        public GameSession Session { get; set; }

        public WorldMap25D Map { get; set; }

        public Action<string> ShowWhy { get; set; }

        public Action Applied { get; set; }

        public Action<string> OpenProvince { get; set; }

        public Action<int> Changed { get; set; }

        public Action OpenGrowth { get; set; }

        public Action OpenLegacy { get; set; }

        public Action OpenTech { get; set; }
    }
}
