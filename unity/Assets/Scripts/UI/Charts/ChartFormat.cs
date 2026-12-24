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
        Dollar,
        DollarLong,
    }

    internal static class ChartFormat
    {
        public static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("id-ID");
        private static readonly string[] Suffixes = { "", " rb", " jt", " M", " T" };

        public static string Value(ChartUnit unit, double value)
        {
            switch (unit)
            {
                case ChartUnit.Percent:
                    return (value * 100.0).ToString(Math.Abs(value) < 0.1 ? "0.#" : "0", Culture) + "%";
                case ChartUnit.Amount:
                    return Amount(value);
                case ChartUnit.Dollar:
                    return MoneyText.Short(value);
                case ChartUnit.DollarLong:
                    return MoneyText.Long(value);
                case ChartUnit.Score:
                    return (value * 100.0).ToString("0", Culture);
                case ChartUnit.Rank:
                    return "#" + value.ToString("0", Culture);
                default:
                    return value.ToString(Math.Abs(value) < 10.0 ? "0.##" : "#,0", Culture);
            }
        }

        public static string Signed(ChartUnit unit, double value)
        {
            if (IsMoney(unit))
            {
                return MoneyText.Change(value);
            }

            string sign = value > 0.0 ? "+" : "−";
            double size = Math.Abs(value);
            double shown = unit == ChartUnit.Percent || unit == ChartUnit.Score ? size * 100.0 : size;
            string text = unit == ChartUnit.Amount ? Amount(size) : shown.ToString("0.#", Culture);
            sign = text == "0" ? string.Empty : sign;
            return sign + text;
        }

        public static string Magnitude(ChartUnit unit, double delta) => Signed(unit, delta).TrimStart('+', '−', '-');

        public static bool IsMoney(ChartUnit unit) => unit == ChartUnit.Dollar || unit == ChartUnit.DollarLong;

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
            return sign + size.ToString(size < 10.0 ? "0.#" : "#,0", Culture) + Suffixes[step];
        }
    }
}
