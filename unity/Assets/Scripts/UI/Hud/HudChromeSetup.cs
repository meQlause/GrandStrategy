using System;

namespace GS.Unity.UI
{
    internal sealed class HudChromeSetup
    {
        public SectionContext Context { get; set; }

        public HudNoticeEvents Notices { get; set; }

        public HudWatchEvents Watch { get; set; }

        public Func<MapModePicker> CreatePicker { get; set; }

        public Action OpenMore { get; set; }

        public Func<bool> IsBusy { get; set; }
    }
}
