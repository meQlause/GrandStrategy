using System;
using UnityEngine;
using UnityEngine.UI;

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
            RectTransform tools = BuildTools(root, setup);
            HideWhile.Attach(_notices.Root, setup.IsBusy);
            HideWhile.Attach(_watch.Root, setup.IsBusy);
            HideWhile.Attach(tools, setup.IsBusy);
        }

        public MapModePicker ModePicker { get; private set; }

        public void Refresh()
        {
            _labels.Refresh(_openArmy);
            _notices.Refresh();
            _watch.Refresh();
            ModePicker.Refresh();
        }

        private RectTransform BuildTools(Transform root, HudChromeSetup setup)
        {
            var corner = new Vector4(1f, 0f, 1f, 0f);
            float bottom = UiMetrics.BottomBarHeight + 8f;
            float right = UiMetrics.IsWide ? -HudWatch.WideWidth : 0f;
            var box = new Vector4(right - 96f, bottom, right - 8f, bottom + 40f);
            RectTransform tools = SectionKit.Area(root, "Tools", corner, box);
            ModePicker = setup.CreatePicker();
            Button map = ModePicker.BuildButton(tools, root);
            Place(map, 0f);
            Place(HudMedal.Button(tools, "More", "menu", setup.OpenMore), 46f);
            return tools;
        }

        private static void Place(Button button, float left) =>
            UiPlace.Set(button.GetComponent<RectTransform>(), Vector4.zero, new Vector4(left, 0f, left + 40f, 40f));
    }
}
