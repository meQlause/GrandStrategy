using System;
using GS.Unity.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class HudSpeedBar
    {
        private const float Gap = 4f;
        private const float Margin = 6f;

        private Button _slower;
        private Button _faster;
        private Text _toggle;
        private Text _speed;

        public static float Width => ToggleWidth + ValueWidth + (StepWidth * 2f) + (Gap * 3f) + Margin;

        private static float ToggleWidth => UiMetrics.IsWide ? 84f : 62f;

        private static float ValueWidth => UiMetrics.IsWide ? 70f : 46f;

        private static float StepWidth => UiMetrics.IsWide ? 54f : 42f;

        public void Build(RectTransform bar, Action onToggle, Action<int> onShift)
        {
            float right = -Margin;
            _faster = Step(bar, ("Faster", "+"), (right, StepWidth), () => onShift(1));
            right -= StepWidth + Gap;
            RectTransform value = UiFactory.Panel(bar, "Speed", UiPalette.Well);
            Place(value, right, ValueWidth);
            _speed = UiFactory.Label(value, "Value", string.Empty, UiMetrics.Font(14f), TextAnchor.MiddleCenter);
            _speed.font = UiFactory.FontOf(UiFontRole.Title);
            UiFactory.Stretch(_speed.rectTransform, 2f, 2f);
            right -= ValueWidth + Gap;
            _slower = Step(bar, ("Slower", "−"), (right, StepWidth), () => onShift(-1));
            right -= StepWidth + Gap;
            Button toggle = Step(bar, ("Toggle", string.Empty), (right, ToggleWidth), onToggle);
            _toggle = toggle.GetComponentInChildren<Text>();
        }

        public void Show(GameSession session)
        {
            _toggle.text = session.IsPaused ? "Jalan" : "Jeda";
            _speed.text = session.Speed.name;
            _speed.color = session.IsPaused ? UiPalette.Muted : UiPalette.BronzeLight;
            _slower.interactable = session.CanSlow;
            _faster.interactable = session.CanHurry;
        }

        private static Button Step(
            RectTransform bar,
            (string Name, string Caption) spec,
            (float Right, float Width) slot,
            Action run
        )
        {
            Button button = UiFactory.ActionButton(
                bar,
                spec.Name,
                spec.Caption,
                run,
                null,
                null,
                UiMetrics.Font(13.5f)
            );
            Place(button.GetComponent<RectTransform>(), slot.Right, slot.Width);
            return button;
        }

        private static void Place(RectTransform rect, float right, float width)
        {
            var corner = new Vector4(1f, 0f, 1f, 1f);
            UiPlace.Set(rect, corner, new Vector4(right - width, 8f, right, -8f));
        }
    }
}
