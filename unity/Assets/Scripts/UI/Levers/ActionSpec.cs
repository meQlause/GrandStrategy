using System;

namespace GS.Unity.UI
{
    internal sealed class ActionSpec
    {
        public ActionSpec(string icon, string title, string line)
        {
            Icon = icon;
            Title = title;
            Line = line;
        }

        public string Icon { get; }

        public string Title { get; }

        public string Line { get; }

        public string Cost { get; set; } = string.Empty;

        public string Lock { get; set; } = string.Empty;

        public Action Run { get; set; }

        public bool IsLocked => Lock.Length > 0 || Run == null;
    }
}
