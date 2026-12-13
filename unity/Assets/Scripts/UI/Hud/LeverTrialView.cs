using System;
using System.Text;
using GS.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class LeverTrialView
    {
        private readonly RectTransform _root;
        private readonly HudReadings _readings;
        private readonly Action _onApplied;
        private LeverView _lever;
        private int _selected;

        public LeverTrialView(Transform parent, HudReadings readings, Action onApplied)
        {
            _root = HudUi.Block(parent, "LeverTrial", HudStyle.Current.colors.paper);
            HudUi.Column(_root.gameObject, 6f, 0);
            _readings = readings;
            _onApplied = onApplied;
        }

        public GameObject Root => _root.gameObject;

        public void Show(HudIndicatorDef def)
        {
            _lever = _readings.Lever(def);
            _root.gameObject.SetActive(_lever != null);
            if (_lever == null)
            {
                return;
            }

            _selected = _lever.CurrentStep;
            Rebuild(def);
        }

        private void Rebuild(HudIndicatorDef def)
        {
            HudStyle style = HudStyle.Current;
            HudUi.Clear(_root);
            Text title = HudUi.Txt(
                _root,
                style.leverTitle + ": " + def.leverLabel,
                style.sizes.bodyFont + 2,
                style.colors.text,
                true
            );
            HudUi.Size(title.gameObject, 0f, style.sizes.bodyFont + 12f, 1f);
            Text now = HudUi.Txt(
                _root,
                string.Format(style.texts.current, _lever.NameOf(_lever.CurrentStep)),
                style.sizes.labelFont,
                style.colors.muted
            );
            HudUi.Size(now.gameObject, 0f, style.sizes.labelFont + 8f, 1f);
            BuildTiers(def);
            BuildProjection();
            BuildApply();
        }

        private void BuildTiers(HudIndicatorDef def)
        {
            HudStyle style = HudStyle.Current;
            RectTransform tiers = UiFactory.Panel(_root, "Tiers", new Color(0f, 0f, 0f, 0f));
            HudUi.Size(tiers.gameObject, 0f, style.sizes.tierHeight, 1f);
            HudUi.Row(tiers.gameObject, 4f, 0).childForceExpandWidth = true;
            for (int step = 0; step < _lever.Range.Names.Count; step++)
            {
                int index = step;
                bool isOn = step == _selected;
                Button tier = UiFactory.ActionButton(
                    tiers,
                    "Tier" + step,
                    _lever.NameOf(step),
                    () =>
                    {
                        _selected = index;
                        Rebuild(def);
                    },
                    style.Of(isOn ? style.colors.ink : style.colors.paperDark),
                    style.Of(isOn ? style.colors.turnText : style.colors.text),
                    style.sizes.labelFont
                );
                HudUi.Size(tier.gameObject, 0f, style.sizes.tierHeight, 1f);
            }
        }

        private void BuildProjection()
        {
            HudStyle style = HudStyle.Current;
            PolicyProjection projection = _readings.Project(_lever.Target, _selected);
            var text = new StringBuilder();
            if (projection != null)
            {
                text.AppendLine(string.Format(style.texts.projection, projection.HorizonMonths));
                foreach (HudIndicatorDef item in style.projection)
                {
                    text.AppendLine(Line(item, projection));
                }
            }

            Text body = HudUi.Txt(_root, text.ToString(), style.sizes.labelFont + 1, style.colors.text);
            body.horizontalOverflow = HorizontalWrapMode.Wrap;
            HudUi.Size(body.gameObject, 0f, (style.sizes.labelFont + 8f) * 5f, 1f);
        }

        private static string Line(HudIndicatorDef item, PolicyProjection projection)
        {
            double baseline = projection.Baseline[item.id];
            double moved = projection.Changed[item.id];
            double delta = moved - baseline;
            string hex = ColorUtility.ToHtmlStringRGB(HudNumbers.Tone(delta, item.inverse));
            string change = HudNumbers.Arrow(delta) + " " + HudNumbers.Delta(item.format, delta);
            return $"{item.label}: {HudNumbers.Value(item.format, moved)}  <color=#{hex}>{change}</color>";
        }

        private void BuildApply()
        {
            HudStyle style = HudStyle.Current;
            bool isChanged = _selected != _lever.CurrentStep;
            Button apply = UiFactory.ActionButton(
                _root,
                "Apply",
                style.texts.apply,
                () =>
                {
                    if (_readings.Apply(_lever.Target, _selected))
                    {
                        _onApplied();
                    }
                },
                style.Of(style.colors.accent),
                style.Of(style.colors.turnText),
                style.sizes.bodyFont
            );
            apply.interactable = isChanged;
            HudUi.Size(apply.gameObject, 0f, style.sizes.tierHeight, 1f);
        }
    }
}
