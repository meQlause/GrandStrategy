using System;

namespace GS.Unity.UI
{
    internal static class UiSound
    {
        public static Action<string> Played { get; set; }

        public static void Click() => Cue("EraThemeAndAudio.PlayClick");

        public static void Cue(string hook) => Played?.Invoke(hook);
    }
}
