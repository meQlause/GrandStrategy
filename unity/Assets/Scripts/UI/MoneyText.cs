using GS.Sim;

namespace GS.Unity.UI
{
    internal static class MoneyText
    {
        public const string Basis = "Dolar AS harga tahun 2000";

        public static bool IsDollar { get; set; }

        private static HudFormatRules Rules => HudStyle.Current.format;

        public static string Short(double value) =>
            IsDollar ? DollarFormat.Value(value, Rules.dollarSuffixes) : Plain(value);

        public static string Long(double value) =>
            IsDollar ? DollarFormat.Value(value, Rules.dollarNames) : Plain(value);

        public static string Change(double delta)
        {
            if (IsDollar)
            {
                return DollarFormat.Delta(delta, Rules.dollarSuffixes);
            }

            return (delta > 0.0 ? "+" : string.Empty) + Plain(delta);
        }

        public static string Cost(SectionContext context, double units) =>
            "Biaya " + Long(context.Sim.Dollars.Now(context.Player, units));

        private static string Plain(double value) => HudFormat.Compact(value, Rules.compactSuffixes, Rules.compactStep);
    }
}
