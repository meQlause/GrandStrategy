using System;
using System.Globalization;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal static class TechText
    {
        private static readonly string[] Levels = { "Rendah", "Normal", "Utama" };

        private static readonly CultureInfo Local = CultureInfo.GetCultureInfo("id-ID");

        public static string Level(int focus) => Levels[focus];

        public static string Percent(double change)
        {
            string size = Math.Abs(change * 100.0).ToString("0.#", Local);
            return (change < 0.0 ? "−" : "+") + size + "%";
        }

        public static string Status(TechStatus status, double progress, double years)
        {
            switch (status)
            {
                case TechStatus.Known:
                    return "Sudah dikuasai";
                case TechStatus.Active:
                    return $"Sedang diteliti, {Math.Floor(progress * 100.0):0}%{Years(years)}";
                case TechStatus.Open:
                    return "Siap diteliti";
                case TechStatus.DeadEnd:
                    return "Terbukti jalan buntu";
                default:
                    return "Terkunci";
            }
        }

        public static Color Tone(TechStatus status)
        {
            switch (status)
            {
                case TechStatus.Known:
                    return UiPalette.BronzeLight;
                case TechStatus.Active:
                    return HudStyle.Current.Of(TechNodeTile.ActiveTone);
                default:
                    return UiPalette.Bronze;
            }
        }

        private static string Years(double years)
        {
            if (double.IsInfinity(years) || years > 99.0)
            {
                return string.Empty;
            }

            return years < 1.0 ? ", kurang dari setahun lagi" : $", sekitar {Math.Round(years):0} tahun lagi";
        }
    }
}
