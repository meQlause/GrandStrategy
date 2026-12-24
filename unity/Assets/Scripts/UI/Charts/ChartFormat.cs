using System;
using System.Globalization;

namespace GS.Unity.UI
{
    internal enum ChartUnit
    {
        Percent,
        Amount,
        Number,
        Rank,
        Score,
    }

    internal static class ChartFormat
    {
        private static readonly CultureInfo Local = CultureInfo.GetCultureInfo("id-ID");
        private static readonly string[] Suffixes = { "", " rb", " jt", " M", " T" };

        public static string Value(ChartUnit unit, double value)
        {
            switch (unit)
            {
                case ChartUnit.Percent:
                    return (value * 100.0).ToString(Math.Abs(value) < 0.1 ? "0.#" : "0", Local) + "%";
                case ChartUnit.Amount:
                    return Amount(value);
                case ChartUnit.Score:
                    return (value * 100.0).ToString("0", Local);
                case ChartUnit.Rank:
                    return "#" + value.ToString("0", Local);
                default:
                    return value.ToString(Math.Abs(value) < 10.0 ? "0.##" : "#,0", Local);
            }
        }

        public static string Signed(ChartUnit unit, double value)
        {
            string sign = value > 0.0 ? "+" : "−";
            double size = Math.Abs(value);
            double shown = unit == ChartUnit.Percent || unit == ChartUnit.Score ? size * 100.0 : size;
            string text = unit == ChartUnit.Amount ? Amount(size) : shown.ToString("0.#", Local);
            return sign + text;
        }

        public static string Magnitude(ChartUnit unit, double delta) => Signed(unit, delta).Substring(1);

        private static string Amount(double value)
        {
            double size = Math.Abs(value);
            int step = 0;
            while (size >= 1000.0 && step < Suffixes.Length - 1)
            {
                size /= 1000.0;
                step++;
            }

            string sign = value < 0.0 ? "−" : string.Empty;
            return sign + size.ToString(size < 10.0 ? "0.#" : "#,0", Local) + Suffixes[step];
        }
    }
}
