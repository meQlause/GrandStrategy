using System;
using GS.Unity.Map;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    public sealed class MapModePicker
    {
        private const string PrefKey = "map_mode";
        private const int GradientSteps = 10;

        private readonly WorldMap25D _map;
        private readonly MapModeColors _colors;
        private readonly Action _onClick;
        private readonly MapPickerLayout _layout;
        private readonly Button[] _rows;
        private Text _buttonText;
        private GameObject _panel;
        private Text _hintText;
        private Text _lowText;
        private Text _highText;
        private Image[] _gradient;

        public MapModePicker(WorldMap25D map, MapModeColors colors, Action onClick)
        {
            _map = map;
            _colors = colors;
            _onClick = onClick;
            _layout = map.Modes.Picker;
            _rows = new Button[map.Modes.All.Length];
        }

        public void BuildButton(Transform bar, Transform root)
        {
            Button button = UiFactory.ActionButton(bar, "MapMode", string.Empty, Toggle, null, null, 16);
            button.gameObject.AddComponent<LayoutElement>().preferredWidth = 175f;
            UiTouchSettings.Current.Widen(button.GetComponent<Image>());
            _buttonText = button.GetComponentInChildren<Text>();
            BuildPanel(root);
            Apply(Saved(), false);
        }

        public void Refresh()
        {
            if (_map.Modes.Of(_map.Mode).hasLegend)
            {
                _map.UpdatePalette(_map.Mode, id => _colors.For(_map.Mode, id));
            }
        }

        private MapOverlayMode Saved()
        {
            int stored = PlayerPrefs.GetInt(PrefKey, (int)MapOverlayMode.Politik);
            return Enum.IsDefined(typeof(MapOverlayMode), stored) ? (MapOverlayMode)stored : MapOverlayMode.Politik;
        }

        private void Toggle()
        {
            _onClick();
            _panel.SetActive(!_panel.activeSelf);
        }

        private void Apply(MapOverlayMode mode, bool shouldSave)
        {
            _map.UpdatePalette(mode, id => _colors.For(mode, id));
            MapModeDef def = _map.Modes.Of(mode);
            _buttonText.text = "Peta: " + def.label;
            ShowLegend(def);
            for (int i = 0; i < _rows.Length; i++)
            {
                UiFactory.SetButtonActive(_rows[i], i == (int)mode);
            }

            if (shouldSave)
            {
                PlayerPrefs.SetInt(PrefKey, (int)mode);
                PlayerPrefs.Save();
            }
        }

        private void Pick(MapOverlayMode mode)
        {
            _onClick();
            Apply(mode, true);
            _panel.SetActive(false);
        }

        private void ShowLegend(MapModeDef def)
        {
            _hintText.text = def.hint;
            _lowText.text = def.hasLegend ? def.lowLabel : string.Empty;
            _highText.text = def.hasLegend ? def.highLabel : string.Empty;
            for (int i = 0; i < _gradient.Length; i++)
            {
                float t = i / (float)(_gradient.Length - 1);
                _gradient[i].gameObject.SetActive(def.hasLegend);
                _gradient[i].color = Color.Lerp(def.lowColor, def.highColor, t);
            }
        }

        private void BuildPanel(Transform root)
        {
            float height = _layout.rowHeight * _rows.Length + _layout.legendHeight + 16f;
            RectTransform rt = UiFactory.BorderedPanel(root, "MapModePanel", UiFactory.PaperPanel);
            rt.anchorMin = new Vector2(0.992f, 0.9f);
            rt.anchorMax = new Vector2(0.992f, 0.9f);
            rt.pivot = new Vector2(1f, 1f);
            rt.sizeDelta = new Vector2(_layout.width, height);
            _panel = rt.gameObject;
            for (int i = 0; i < _rows.Length; i++)
            {
                _rows[i] = BuildRow(rt, i);
            }

            BuildLegend(rt);
            _panel.SetActive(false);
        }

        private Button BuildRow(RectTransform panel, int index)
        {
            MapModeDef def = _map.Modes.All[index];
            var mode = (MapOverlayMode)Enum.Parse(typeof(MapOverlayMode), def.id);
            Button row = UiFactory.ActionButton(
                panel,
                "Mode_" + def.id,
                def.label,
                () => Pick(mode),
                null,
                null,
                _layout.fontSize
            );
            RectTransform rrt = row.GetComponent<RectTransform>();
            rrt.anchorMin = new Vector2(0f, 1f);
            rrt.anchorMax = new Vector2(1f, 1f);
            rrt.pivot = new Vector2(0.5f, 1f);
            rrt.sizeDelta = new Vector2(-16f, _layout.rowHeight - 6f);
            rrt.anchoredPosition = new Vector2(0f, -8f - index * _layout.rowHeight);
            return row;
        }

        private void BuildLegend(RectTransform panel)
        {
            float area = _layout.legendHeight;
            _hintText = NewLegendLabel(panel, "Hint", TextAnchor.UpperCenter, UiFactory.TextMuted);
            _lowText = NewLegendLabel(panel, "Low", TextAnchor.UpperLeft, null);
            _highText = NewLegendLabel(panel, "High", TextAnchor.UpperRight, null);
            Place(_hintText.rectTransform, 0f, area * 0.6f, 1f, area);
            Place(_lowText.rectTransform, 0f, 0f, 0.5f, area * 0.38f);
            Place(_highText.rectTransform, 0.5f, 0f, 1f, area * 0.38f);
            _gradient = new Image[GradientSteps];
            for (int i = 0; i < GradientSteps; i++)
            {
                RectTransform cell = UiFactory.Panel(panel, "Grad" + i, Color.white);
                cell.anchorMin = new Vector2(0.06f + 0.88f * i / GradientSteps, 0f);
                cell.anchorMax = new Vector2(0.06f + 0.88f * (i + 1) / GradientSteps, 0f);
                cell.offsetMin = new Vector2(0f, area * 0.42f);
                cell.offsetMax = new Vector2(0f, area * 0.56f);
                _gradient[i] = cell.GetComponent<Image>();
            }
        }

        private Text NewLegendLabel(RectTransform panel, string name, TextAnchor anchor, Color? color)
        {
            return UiFactory.Label(panel, name, string.Empty, _layout.legendFontSize, anchor, color);
        }

        private static void Place(RectTransform rt, float minX, float minY, float maxX, float maxY)
        {
            rt.anchorMin = new Vector2(minX, 0f);
            rt.anchorMax = new Vector2(maxX, 0f);
            rt.offsetMin = new Vector2(12f, minY);
            rt.offsetMax = new Vector2(-12f, maxY);
        }
    }
}
