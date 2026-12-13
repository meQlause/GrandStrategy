using GS.Unity.Map;
using GS.Unity.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class HudTopBar
    {
        private static readonly string[] TurnNames = { "+1 Minggu", "+1 Bulan", "+1 Tahun" };
        private static readonly int[] TurnWeeks = { 1, 4, 52 };

        private readonly GameSession _session;
        private readonly WorldMap25D _map;
        private readonly HudReadings _readings;
        private readonly HudIndicatorChip[] _chips;
        private Text _nationName;
        private Text _nationSub;
        private Text _dateText;
        private Text _weekText;
        private NationFlagSwatch _flag;

        public HudTopBar(GameSession session, WorldMap25D map, HudReadings readings)
        {
            _session = session;
            _map = map;
            _readings = readings;
            _chips = new HudIndicatorChip[HudStyle.Current.indicators.Length];
        }

        public MapModePicker ModePicker { get; private set; }

        public void Build(Transform root, HudTopBarEvents events, EraThemeAndAudio theme)
        {
            HudStyle style = HudStyle.Current;
            RectTransform bar = HudUi.Block(root, "TopBar", style.colors.paper, style.colors.ink);
            HudUi.Anchor(bar, 0.004f, style.sizes.topBarMinY, 0.996f, style.sizes.topBarMaxY);
            HudUi.Row(bar.gameObject, 8f, 8).childAlignment = TextAnchor.MiddleCenter;
            BuildNation(bar);
            BuildDate(bar);
            BuildTurns(bar, events.Advance);
            for (int index = 0; index < _chips.Length; index++)
            {
                HudIndicatorDef def = style.indicators[index];
                _chips[index] = new HudIndicatorChip(bar, def, () => events.Tapped(def), () => events.Held(def));
            }

            var colors = new MapModeColors(_session, _map.Modes);
            ModePicker = new MapModePicker(_map, colors, () => theme?.PlayClick());
            ModePicker.BuildButton(bar, root);
            BuildMore(bar, events.OpenMore);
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
            _flag.Show(_map.Colors, _session.PlayerCountryId);
            _dateText.text = _session.YearText();
            _weekText.text = string.Format(HudStyle.Current.texts.week, _session.WeekOfYear());
            foreach (HudIndicatorChip chip in _chips)
            {
                chip.Show(_readings);
            }
        }

        private void BuildNation(Transform bar)
        {
            HudStyle style = HudStyle.Current;
            RectTransform nat = UiFactory.Panel(bar, "NationBox", new Color(0f, 0f, 0f, 0f));
            HudUi.Size(nat.gameObject, 210f, 0f);
            _flag = new NationFlagSwatch(nat);
            _nationName = HudUi.Txt(nat, string.Empty, style.sizes.bodyFont + 2, style.colors.text, true);
            HudUi.Anchor(_nationName.rectTransform, 0.18f, 0.46f, 1f, 1f);
            _nationSub = HudUi.Txt(nat, string.Empty, style.sizes.labelFont, style.colors.muted);
            HudUi.Anchor(_nationSub.rectTransform, 0.18f, 0f, 1f, 0.48f);
        }

        private void BuildDate(Transform bar)
        {
            HudStyle style = HudStyle.Current;
            RectTransform box = UiFactory.Panel(bar, "DateBox", new Color(0f, 0f, 0f, 0f));
            HudUi.Size(box.gameObject, 120f, 0f);
            _dateText = HudUi.Txt(box, string.Empty, style.sizes.titleFont - 4, style.colors.text, true);
            HudUi.Anchor(_dateText.rectTransform, 0f, 0.42f, 1f, 1f);
            _weekText = HudUi.Txt(box, string.Empty, style.sizes.labelFont, style.colors.muted);
            HudUi.Anchor(_weekText.rectTransform, 0f, 0f, 1f, 0.46f);
        }

        private void BuildTurns(Transform bar, System.Action<int> advance)
        {
            HudStyle style = HudStyle.Current;
            for (int index = 0; index < TurnNames.Length; index++)
            {
                int weeks = TurnWeeks[index];
                Button turn = UiFactory.ActionButton(
                    bar,
                    "Turn" + weeks,
                    TurnNames[index],
                    () => advance(weeks),
                    style.Of(style.colors.ink),
                    style.Of(style.colors.turnText),
                    style.sizes.labelFont + 1
                );
                HudUi.Size(turn.gameObject, style.sizes.turnWidth, 0f);
            }
        }

        private void BuildMore(Transform bar, System.Action openMore)
        {
            HudStyle style = HudStyle.Current;
            Button more = UiFactory.ActionButton(
                bar,
                "More",
                style.texts.lainnya,
                openMore,
                style.Of(style.colors.paperDark),
                style.Of(style.colors.text),
                style.sizes.bodyFont
            );
            HudUi.Size(more.gameObject, 112f, 0f);
        }
    }
}
