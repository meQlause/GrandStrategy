using System;
using System.Globalization;

namespace GS.Sim
{
    public static class HudFormat
    {
        private const string Minus = "\u2212";
        private static readonly CultureInfo Culture = new CultureInfo("id-ID");

        public static string WithSign(double value, int decimals)
        {
            double rounded = Math.Round(value, decimals);
            return SignOf(rounded) + Math.Abs(rounded).ToString("N" + decimals, Culture);
        }

        public static string Percent(double fraction) => Math.Round(fraction * 100.0).ToString("0", Culture) + "%";

        public static string Compact(double value, string[] suffixes, double step)
        {
            string[] checkedSuffixes = suffixes ?? throw new ArgumentNullException(nameof(suffixes));
            double magnitude = Math.Abs(value);
            int index = 0;
            while (magnitude >= step && index < checkedSuffixes.Length - 1)
            {
                magnitude /= step;
                index++;
            }

            string number = magnitude.ToString(magnitude >= 100.0 ? "0" : "0.##", Culture);
            return (value < 0.0 ? Minus : string.Empty) + number + checkedSuffixes[index];
        }

        private static string SignOf(double rounded)
        {
            if (rounded == 0.0)
            {
                return string.Empty;
            }

            return rounded > 0.0 ? "+" : Minus;
        }
    }
}
