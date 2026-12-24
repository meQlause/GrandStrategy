using System;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class ProgressHero
    {
        private const float Height = 112f;
        private const float Side = 12f;

        private readonly Image _icon;
        private readonly Text _title;
        private readonly Text _line;
        private readonly Text _score;
        private readonly RectTransform _fill;
        private readonly Text[] _names;

        public ProgressHero(RectTransform column)
        {
            RectTransform block = SectionKit.Block(column, "Hero", Height);
            RectTransform well = SectionKit.Well(block, new Vector4(0f, 0f, 1f, 1f), new Vector4(0f, 4f, 0f, 0f));
            Image medal = LeverArt.Piece(well, "medali");
            var corner = new Vector4(0f, 1f, 0f, 1f);
            UiPlace.Set(medal.rectTransform, corner, new Vector4(10f, -56f, 56f, -10f));
            _icon = LeverArt.Icon(medal.transform, "benih", UiPalette.BronzeLight);
            UiPlace.Set(_icon.rectTransform, new Vector4(0f, 0f, 1f, 1f), new Vector4(11f, 11f, -11f, -11f));
            _title = Write(well, 19f, new Vector4(66f, -36f, -80f, -8f));
            _title.font = UiFactory.FontOf(UiFontRole.Title);
            _title.color = UiPalette.BronzeLight;
            _line = Write(well, 12f, new Vector4(66f, -56f, -12f, -36f));
            _line.color = UiPalette.Muted;
            _score = Write(well, 19f, new Vector4(66f, -36f, -12f, -8f));
            _score.alignment = TextAnchor.MiddleRight;
            _score.font = UiFactory.FontOf(UiFontRole.Title);
            RectTransform track = UiFactory.Panel(well, "Track", Color.white);
            UiSkin.Sliced(track.GetComponent<Image>(), "batang_alur");
            var bottom = new Vector4(0f, 0f, 1f, 0f);
            UiPlace.Set(track, bottom, new Vector4(Side, 27f, -Side, 39f));
            _fill = UiFactory.Panel(track, "Fill", Color.white);
            UiSkin.Sliced(_fill.GetComponent<Image>(), "batang_isi");
            _fill.GetComponent<Image>().color = UiPalette.BronzeFill;
            _names = BuildSteps(well, track);
        }

        public void Show(double level)
        {
            int current = ProgressScale.ClassOf(level);
            UiSkin.Simple(_icon, "Ikon/" + ProgressScale.Classes[current].icon);
            _icon.color = UiPalette.BronzeLight;
            _title.text = ProgressScale.Classes[current].name;
            _score.text = Points(level) + " / 100";
            _line.text = Next(level, current);
            HudUi.Anchor(_fill, 0f, 0f, Mathf.Clamp01((float)level), 1f);
            for (int index = 0; index < _names.Length; index++)
            {
                _names[index].color = index == current ? UiPalette.BronzeLight : UiPalette.Muted;
            }
        }

        private static string Next(double level, int current)
        {
            if (current + 1 >= ProgressScale.Classes.Count)
            {
                return "Sudah di kelas tertinggi";
            }

            ProgressClass next = ProgressScale.Classes[current + 1];
            int gap = Math.Max(1, (int)Math.Ceiling((next.min - level) * 100.0));
            return $"Kurang {gap} poin untuk {next.name}";
        }

        private static int Points(double level) => (int)Math.Floor(level * 100.0);

        private static Text[] BuildSteps(RectTransform well, RectTransform track)
        {
            var names = new Text[ProgressScale.Classes.Count];
            for (int index = 0; index < names.Length; index++)
            {
                float from = (float)ProgressScale.Classes[index].min;
                float upTo = index + 1 < names.Length ? (float)ProgressScale.Classes[index + 1].min : 1f;
                RectTransform strip = SectionKit.Area(
                    well,
                    "Steps",
                    new Vector4(0f, 0f, 1f, 0f),
                    new Vector4(Side, 7f, -Side, 25f)
                );
                RectTransform slot = SectionKit.Area(strip, "Step", new Vector4(from, 0f, upTo, 1f), Vector4.zero);
                names[index] = SectionKit.Write(slot, ProgressScale.Classes[index].name, 12f, TextAnchor.MiddleCenter);
                names[index].horizontalOverflow = HorizontalWrapMode.Overflow;
                if (index > 0)
                {
                    UiFrame.AddRule(
                        track,
                        new Vector4(from, 0f, from, 1f),
                        new Vector4(-0.75f, -3f, 0.75f, 3f),
                        UiPalette.BronzeLight
                    );
                }
            }

            return names;
        }

        private static Text Write(RectTransform well, float size, Vector4 box)
        {
            RectTransform area = SectionKit.Area(well, "Line", new Vector4(0f, 1f, 1f, 1f), box);
            return SectionKit.Write(area, string.Empty, size);
        }
    }
}
