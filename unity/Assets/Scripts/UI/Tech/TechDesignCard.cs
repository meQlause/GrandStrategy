using System;
using System.Collections.Generic;
using GS.Research;
using GS.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class TechDesignCard
    {
        private const float LineHeight = 14.5f;
        private const float HeadHeight = 21f;
        private const float NoteHeight = 15f;
        private const string Quiet = "#24272a";

        private readonly TechDirection _direction;
        private readonly IReadOnlyList<TechGainReading> _gains;
        private readonly bool _isChosen;

        public TechDesignCard(TechDirection direction, IReadOnlyList<TechGainReading> gains, bool isChosen)
        {
            _direction = direction;
            _gains = gains;
            _isChosen = isChosen;
        }

        public void Add(RectTransform column, Action pick)
        {
            float height = HeadHeight + (_gains.Count * LineHeight) + NoteHeight + 4f;
            RectTransform block = SectionKit.Block(column, "Design_" + _direction.DirectionId, height);
            Image edge = block.GetComponent<Image>();
            edge.color = _isChosen ? UiPalette.Bronze : UiPalette.Line;
            Color back = _isChosen ? UiPalette.Selected : HudStyle.Current.Of(Quiet);
            Image fill = UiFactory.Panel(block, "Fill", back).GetComponent<Image>();
            fill.raycastTarget = false;
            UiPlace.Set(fill.rectTransform, new Vector4(0f, 0f, 1f, 1f), new Vector4(1.2f, 1.2f, -1.2f, -1.2f));
            Text title = Line(block, _direction.Name, 1f, 14f);
            title.font = UiFactory.FontOf(UiFontRole.Strong);
            Image gem = LeverArt.Piece(block, _isChosen ? "permata_isi" : "permata_kosong");
            UiPlace.Set(gem.rectTransform, new Vector4(1f, 1f, 1f, 1f), new Vector4(-21f, -18f, -6f, -3f));
            for (int index = 0; index < _gains.Count; index++)
            {
                Gain(block, _gains[index], HeadHeight + (index * LineHeight));
            }

            string note = _direction.Gain + ", tetapi " + _direction.Loss;
            Text words = Line(block, char.ToUpperInvariant(note[0]) + note.Substring(1), height - NoteHeight - 3f, 12f);
            words.color = UiPalette.Muted;
            words.resizeTextForBestFit = true;
            words.resizeTextMaxSize = words.fontSize;
            words.resizeTextMinSize = UiMetrics.Font(12f) - 4;
            words.verticalOverflow = VerticalWrapMode.Truncate;
            if (pick != null)
            {
                TechNodeTile.Press(block, "Pick_" + _direction.DirectionId, pick);
            }
        }

        private static void Gain(RectTransform block, TechGainReading gain, float top)
        {
            Line(block, gain.Name, top, 13f);
            Text value = Line(block, TechText.Percent(gain.Change), top, 13.5f);
            value.alignment = TextAnchor.MiddleRight;
            value.font = UiFactory.FontOf(UiFontRole.Strong);
            value.color = gain.IsGood ? UiPalette.Good : UiPalette.Bad;
        }

        private static Text Line(RectTransform block, string value, float top, float size)
        {
            var line = new Vector4(8f, -top - LineHeight - 2f, -8f, -top);
            RectTransform area = SectionKit.Area(block, "Line", new Vector4(0f, 1f, 1f, 1f), line);
            return SectionKit.Write(area, value, size);
        }
    }
}
