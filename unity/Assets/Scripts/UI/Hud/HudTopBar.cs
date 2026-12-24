using GS.Unity.Map;
using GS.Unity.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class HudTopBar
    {
        private static float NationWidth => UiMetrics.IsWide ? 204f : 184f;

        private readonly GameSession _session;
        private readonly WorldMap25D _map;
        private readonly HudReadings _readings;
        private readonly HudIndicatorChip[] _chips;
        private Text _nationName;
        private Text _nationSub;
        private Text _code;
        private NationFlagSwatch _flag;

        public HudTopBar(GameSession session, WorldMap25D map, HudReadings readings)
        {
            _session = session;
            _map = map;
            _readings = readings;
            _chips = new HudIndicatorChip[HudStyle.Current.indicators.Length];
        }

        public void Build(Transform root, HudTopBarEvents events)
        {
            RectTransform bar = UiFactory.Panel(root, "TopBar", UiPalette.Panel);
            var top = new Vector4(0f, 1f, 1f, 1f);
            UiPlace.Set(bar, top, new Vector4(0f, -UiMetrics.TopBarHeight, 0f, 0f));
            UiFrame.AddRule(
                bar,
                Vector4.zero + new Vector4(0f, 0f, 1f, 0f),
                new Vector4(0f, -2f, 0f, 0f),
                UiPalette.BronzeFill
            );
            RectTransform chips = SectionKit.Area(bar, "Chips", new Vector4(0f, 0f, 1f, 1f), Vector4.zero);
            chips.offsetMin = new Vector2(UiMetrics.Units(NationWidth), 0f);
            HudUi.Row(chips.gameObject, UiMetrics.Units(2f), 0).childForceExpandWidth = true;
            for (int index = 0; index < _chips.Length; index++)
            {
                HudIndicatorDef def = HudStyle.Current.indicators[index];
                _chips[index] = new HudIndicatorChip(chips, def, () => events.Tapped(def), () => events.Held(def));
                HudUi.Size(chips.GetChild(index).gameObject, 0f, 0f, 1f);
            }

            Image emblem = BuildNation(bar);
            Button more = LeverArt.Hit(emblem.transform, "More", events.Emblem);
            UiFactory.Stretch(more.GetComponent<RectTransform>());
        }

        public void Select(string indicatorId)
        {
            for (int index = 0; index < _chips.Length; index++)
            {
                _chips[index].SetSelected(HudStyle.Current.indicators[index].id == indicatorId);
            }
        }

        public string SummaryOf(HudIndicatorDef def)
        {
            int index = System.Array.IndexOf(HudStyle.Current.indicators, def);
            return _chips[index].Summary(_readings);
        }

        public void Refresh(string name, string subtitle)
        {
            _nationName.text = name;
            _nationSub.text = subtitle;
            _code.text = _session.PlayerCountryId.ToUpperInvariant();
            bool hasFlag = _flag.Show(_map.Colors, _session.PlayerCountryId);
            _code.enabled = !hasFlag;
            foreach (HudIndicatorChip chip in _chips)
            {
                chip.Show(_readings);
            }
        }

        private Image BuildNation(RectTransform bar)
        {
            var corner = new Vector4(0f, 1f, 0f, 1f);
            float size = UiMetrics.IsWide ? 74f : 58f;
            Image emblem = LeverArt.Piece(bar, "emblem");
            UiPlace.Set(emblem.rectTransform, corner, new Vector4(3f, -size - 2f, size + 3f, -2f));
            _flag = new NationFlagSwatch(emblem.transform);
            RectTransform face = SectionKit.Area(emblem.transform, "Code", new Vector4(0f, 0f, 1f, 1f), Vector4.zero);
            _code = SectionKit.Write(face, string.Empty, 13f, TextAnchor.MiddleCenter);
            _code.font = UiFactory.FontOf(UiFontRole.Title);
            float left = size + 8f;
            float lift = UiMetrics.IsWide ? 4f : 0f;
            _nationName = Line(bar, 15.5f + (lift / 3f), new Vector4(left, -26f - lift, NationWidth, -4f - lift));
            _nationName.font = UiFactory.FontOf(UiFontRole.Title);
            _nationName.resizeTextMaxSize = _nationName.fontSize;
            _nationName.resizeTextMinSize = UiMetrics.Font(12f);
            _nationName.resizeTextForBestFit = true;
            _nationSub = Line(bar, 11.5f, new Vector4(left, -42f - (lift * 1.5f), NationWidth, -25f - (lift * 1.5f)));
            _nationSub.color = UiPalette.Muted;
            emblem.raycastTarget = true;
            return emblem;
        }

        private static Text Line(RectTransform bar, float size, Vector4 box)
        {
            Text text = UiFactory.Label(bar, "Nation", string.Empty, UiMetrics.Font(size));
            UiPlace.Set(text.rectTransform, new Vector4(0f, 1f, 0f, 1f), box);
            text.raycastTarget = false;
            return text;
        }
    }
}
