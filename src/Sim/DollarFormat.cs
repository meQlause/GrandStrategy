using System;
using System.Globalization;

namespace GS.Sim
{
    public static class DollarFormat
    {
        private const string Minus = "\u2212";
        private const double Step = 1000.0;
        private static readonly CultureInfo Culture = new CultureInfo("id-ID");

        public static string Value(double dollars, string[] suffixes) =>
            (dollars < 0.0 && !IsZero(dollars) ? Minus : string.Empty) + Body(dollars, suffixes);

        public static string Delta(double dollars, string[] suffixes)
        {
            if (IsZero(dollars))
            {
                return Body(0.0, suffixes);
            }

            return (dollars > 0.0 ? "+" : Minus) + Body(dollars, suffixes);
        }

        private static bool IsZero(double dollars) => Math.Abs(dollars) < 0.5;

        private static string Body(double dollars, string[] suffixes)
        {
            string[] names = suffixes ?? throw new ArgumentNullException(nameof(suffixes));
            double size = IsZero(dollars) ? 0.0 : Math.Abs(dollars);
            int index = 0;
            while (Rounded(size) >= Step && index < names.Length - 1)
            {
                size /= Step;
                index++;
            }

            string number = Rounded(size).ToString("#,0.##", Culture);
            return "$" + number + names[index];
        }

        private static double Rounded(double size)
        {
            int decimals = size >= 10.0 ? 1 : 2;
            return Math.Round(size, size >= 100.0 ? 0 : decimals, MidpointRounding.AwayFromZero);
        }
    }
}
