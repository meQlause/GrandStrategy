using System;
using GS.Unity.Map;
using GS.Unity.Sim;

namespace GS.Unity.UI
{
    internal sealed class HudSheetsSetup
    {
        public GameSession Session { get; set; }

        public WorldMap25D Map { get; set; }

        public HudReadings Readings { get; set; }

        public Action Refresh { get; set; }
    }
}
