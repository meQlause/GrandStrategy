using System;
using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class HudChrome
    {
        private readonly HudWatch _watch;
        private readonly HudNotices _notices;
        private readonly MapLabels _labels;
        private readonly Action _openArmy;

        public HudChrome(Transform root, HudChromeSetup setup)
        {
            _labels = MapLabels.Build(root, setup.Context);
            _openArmy = setup.Watch.Army;
            _notices = new HudNotices(setup.Context, setup.Notices);
            _notices.Build(root);
            _watch = new HudWatch(setup.Context, setup.Watch);
            _watch.Build(root);
            ModePicker = setup.CreatePicker();
            ModePicker.Build(root);
            HideWhile.Attach(_notices.Root, setup.IsBusy);
            HideWhile.Attach(_watch.Root, setup.IsBusy);
        }

        public MapModePicker ModePicker { get; private set; }

        public void Refresh()
        {
            _labels.Refresh(_openArmy);
            _notices.Refresh();
            _watch.Refresh();
            ModePicker.Refresh();
        }
    }
}
