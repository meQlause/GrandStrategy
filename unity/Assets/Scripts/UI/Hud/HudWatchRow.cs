using System;

namespace GS.Unity.UI
{
    internal sealed class HudWatchRow
    {
        public HudWatchRow(string icon, string name, Action open)
        {
            Icon = icon;
            Name = name;
            Open = open;
        }

        public string Icon { get; }

        public string Name { get; }

        public Action Open { get; }

        public float Share { get; set; } = -1f;

        public string Value { get; set; } = string.Empty;
    }
}
