using GS.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class HudNumbers
    {
        private const string Percent = "percent";
        private const string Compact = "compact";

        public static string Value(string format, double value)
        {
            HudFormatRules rules = HudStyle.Current.format;
            switch (format)
            {
                case Percent:
                    return HudFormat.Percent(value);
                case Compact:
                    return HudFormat.Compact(value, rules.compactSuffixes, rules.compactStep);
                default:
                    return HudFormat.WithSign(value, 1).TrimStart('+');
            }
        }

        public static string Delta(string format, double delta)
        {
            HudFormatRules rules = HudStyle.Current.format;
            if (System.Math.Abs(delta) < rules.zeroEpsilon)
            {
                return "0";
            }

            string sign = delta > 0.0 ? "+" : string.Empty;
            switch (format)
            {
                case Percent:
                    return HudFormat.WithSign(delta * 100.0, 1);
                case Compact:
                    return sign + HudFormat.Compact(delta, rules.compactSuffixes, rules.compactStep);
                default:
                    return HudFormat.WithSign(delta, 1);
            }
        }

        public static void ShowArrow(Image arrow, double delta, Color tone)
        {
            arrow.enabled = System.Math.Abs(delta) >= HudStyle.Current.format.zeroEpsilon;
            UiSkin.Simple(arrow, delta > 0.0 ? "panah_naik" : "panah_turun");
            arrow.color = tone;
        }

        public static Color Tone(double delta, bool inverse)
        {
            HudStyle style = HudStyle.Current;
            if (System.Math.Abs(delta) < style.format.zeroEpsilon)
            {
                return style.Of(style.colors.muted);
            }

            bool isGood = (delta > 0.0) != inverse;
            return style.Of(isGood ? style.colors.good : style.colors.bad);
        }
    }
}
