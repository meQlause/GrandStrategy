using UnityEngine;

namespace GS.Unity.UI
{
    internal readonly struct TableCell
    {
        public TableCell(string text, double? share = null, Color? tone = null)
        {
            Text = text;
            Share = share;
            Tone = tone;
        }

        public string Text { get; }

        public double? Share { get; }

        public Color? Tone { get; }

        public static TableCell Percent(double share) =>
            new TableCell(ChartFormat.Value(ChartUnit.Percent, share), share);
    }
}
