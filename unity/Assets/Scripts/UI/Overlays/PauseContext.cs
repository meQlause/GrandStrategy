using System;
using GS.Unity.Map;
using GS.Unity.Sim;

namespace GS.Unity.UI
{
    internal sealed class PauseContext
    {
        public GameSession Session { get; set; }

        public EraThemeAndAudio Theme { get; set; }

        public LiveMapMarkers Markers { get; set; }

        public LivingWorld3D LivingWorld { get; set; }

        public Action ReturnToMenu { get; set; }
    }
}
