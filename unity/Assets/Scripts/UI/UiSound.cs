using System;

namespace GS.Unity.UI
{
    internal static class UiSound
    {
        public static Action Pressed { get; set; }

        public static void Click() => Pressed?.Invoke();
    }
}
