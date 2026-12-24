using System;

namespace GS.Unity.UI
{
    internal sealed class HudNotice
    {
        public HudNotice(string icon, string title, string line)
        {
            Icon = icon;
            Title = title;
            Line = line;
        }

        public string Icon { get; }

        public string Title { get; }

        public string Line { get; }

        public bool IsUrgent { get; set; }

        public Action Open { get; set; }
    }
}
