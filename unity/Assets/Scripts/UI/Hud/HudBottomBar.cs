using System;
using GS.Unity.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class HudBottomBar
    {
        private static readonly string[] Names = { "Negara", "Ekonomi", "Militer", "Riset", "Dunia" };

        private static readonly (string Label, int Weeks)[] Turns =
        {
            ("+1 minggu", 1),
            ("+1 bulan", 4),
            ("+1 tahun", 52),
        };

        private static readonly float[] PhoneWidths = { 94f, 104f, 94f, 82f, 90f };

        private static readonly float[] WideWidths = { 128f, 130f, 112f, 110f, 112f };

        private readonly Image[] _faces = new Image[Names.Length];
        private readonly Image[] _marks = new Image[Names.Length];
        private Text _year;
        private Text _week;

        public static string NameOf(int index) => Names[index];

        public static int Count => Names.Length;

        private static float[] Widths => UiMetrics.IsWide ? WideWidths : PhoneWidths;

        private static float TurnWidth => UiMetrics.IsWide ? 90f : 64f;

        public void Build(Transform root, HudBottomBarEvents events)
        {
            RectTransform bar = UiFactory.Panel(root, "BottomBar", UiPalette.Panel);
            var bottom = new Vector4(0f, 0f, 1f, 0f);
            UiPlace.Set(bar, bottom, new Vector4(0f, 0f, 0f, UiMetrics.BottomBarHeight));
            UiFrame.AddRule(bar, new Vector4(0f, 1f, 1f, 1f), new Vector4(0f, 0f, 0f, 2f), UiPalette.BronzeFill);
            float left = 0f;
            for (int index = 0; index < Names.Length; index++)
            {
                Nav(bar, index, left, events.Pick);
                left += Widths[index];
            }

            UiFrame.AddRule(bar, Vector4.zero, new Vector4(left + 3f, 12f, left + 4f, 44f), UiPalette.BronzeFill);
            if (UiMetrics.IsWide)
            {
                Entry(bar, ("semua_tuas", "Semua tuas"), (left + 14f, 146f), events.Levers);
                Entry(bar, ("bandingkan", "Bandingkan"), (left + 166f, 150f), events.Compare);
            }
            else
            {
                Tool(bar, "AllLevers", "semua_tuas", (left + 8f, events.Levers));
                Tool(bar, "Compare", "bandingkan", (left + 48f, events.Compare));
            }

            BuildDate(bar);
            BuildTurns(bar, events.Advance);
        }

        public void Show(GameSession session)
        {
            _year.text = session.YearText();
            _week.text = "minggu " + session.WeekOfYear() + (session.IsBusy ? "..." : string.Empty);
            _week.color = session.IsBusy ? UiPalette.BronzeLight : UiPalette.Muted;
        }

        public void SetActive(int active)
        {
            for (int index = 0; index < _faces.Length; index++)
            {
                _faces[index].color = index == active ? UiPalette.Selected : Color.clear;
                _marks[index].color = index == active ? UiPalette.BronzeLight : Color.clear;
            }
        }

        private void Nav(RectTransform bar, int index, float left, Action<int> onPick)
        {
            (string, string) spec = (Names[index].ToLowerInvariant(), Names[index]);
            Button face = Entry(bar, spec, (left, Widths[index]), () => onPick(index));
            face.name = "Nav_" + Names[index];
            _faces[index] = face.GetComponent<Image>();
            _faces[index].sprite = null;
            _faces[index].color = Color.clear;
            var top = new Vector4(0f, 1f, 1f, 1f);
            RectTransform mark = SectionKit.Area(face.transform, "Mark", top, new Vector4(0f, -1f, 0f, 2f));
            _marks[index] = mark.GetComponent<Image>();
        }

        private static Button Entry(
            RectTransform bar,
            (string Icon, string Caption) spec,
            (float Left, float Width) slot,
            Action run
        )
        {
            string name = spec.Icon == "semua_tuas" ? "AllLevers" : "Compare";
            Button face = LeverArt.Hit(bar, name, run);
            var corner = new Vector4(0f, 0f, 0f, 1f);
            var box = new Vector4(slot.Left, 0f, slot.Left + slot.Width, 0f);
            UiPlace.Set(face.GetComponent<RectTransform>(), corner, box);
            Image medal = HudMedal.Add(face.transform, spec.Icon, 36f);
            var middle = new Vector4(0f, 0.5f, 0f, 0.5f);
            UiPlace.Set(medal.rectTransform, middle, new Vector4(6f, -18f, 42f, 18f));
            Text label = LeverArt.Write(face.transform, spec.Caption, 14f, new Vector4(48f, 0f, 0f, 0f));
            label.font = UiFactory.FontOf(UiFontRole.Strong);
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            return face;
        }

        private static void Tool(RectTransform bar, string name, string icon, (float Left, Action Run) spec)
        {
            Button button = HudMedal.Button(bar, name, icon, spec.Run);
            var corner = new Vector4(0f, 0f, 0f, 1f);
            var box = new Vector4(spec.Left, 0f, spec.Left + 40f, 0f);
            UiPlace.Set(button.GetComponent<RectTransform>(), corner, box);
        }

        private static float TurnLeft => (Turns.Length * (TurnWidth + 5f)) + 1f;

        private void BuildDate(RectTransform bar)
        {
            var corner = new Vector4(1f, 0f, 1f, 1f);
            RectTransform box = SectionKit.Area(
                bar,
                "Date",
                corner,
                new Vector4(-TurnLeft - 56f, 0f, -TurnLeft - 8f, 0f)
            );
            _year = LeverArt.Write(box, string.Empty, 16f, new Vector4(0f, 18f, 0f, 0f));
            _year.font = UiFactory.FontOf(UiFontRole.Title);
            _year.alignment = TextAnchor.MiddleRight;
            _week = LeverArt.Write(box, string.Empty, 11f, new Vector4(0f, 0f, 0f, -24f));
            _week.alignment = TextAnchor.MiddleRight;
            _week.color = UiPalette.Muted;
            _week.horizontalOverflow = HorizontalWrapMode.Overflow;
        }

        private static void BuildTurns(RectTransform bar, Action<int> advance)
        {
            for (int index = 0; index < Turns.Length; index++)
            {
                int weeks = Turns[index].Weeks;
                Button turn = UiFactory.ActionButton(
                    bar,
                    "Turn" + weeks,
                    Turns[index].Label,
                    () => advance(weeks),
                    null,
                    null,
                    UiMetrics.Font(12.5f)
                );
                float right = -6f - ((Turns.Length - 1 - index) * (TurnWidth + 5f));
                var corner = new Vector4(1f, 0f, 1f, 1f);
                var box = new Vector4(right - TurnWidth, 8f, right, -8f);
                UiPlace.Set(turn.GetComponent<RectTransform>(), corner, box);
            }
        }
    }
}
