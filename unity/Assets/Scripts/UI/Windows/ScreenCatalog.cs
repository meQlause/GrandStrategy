using System.Collections.Generic;
using System.Linq;

namespace GS.Unity.UI
{
    internal static class ScreenCatalog
    {
        public const int Economy = 1;
        public const int StimulusTab = 3;
        public const int World = 4;

        private static readonly string[] Names = { "Negara", "Ekonomi", "Militer", "Riset", "Dunia" };

        private static readonly string[] Icons = { "negara", "ekonomi", "militer", "riset", "dunia" };

        private static readonly string[][] Tabs =
        {
            new[] { "Ikhtisar", "Kesejahteraan & kerja", "Kebijakan & teknologi", "Arah Negara" },
            new[] { "Anggaran & pajak", "Utang & cadangan", "Dagang" },
            new[] { "Pasukan", "Produksi & stok", "Front & perang", "Damai" },
            new[] { "Riset", "Program AI" },
            new[] { "Diplomasi", "Organisasi", "Intelijen", "Iklim", "Peringkat" },
        };

        private static readonly string[] EconomyTabs = Tabs[Economy].Append("Subsidi & stimulus").ToArray();

        public static bool HasStimulus { get; set; }

        public static int Count => Names.Length;

        public static string NameOf(int screen) => Names[screen];

        public static string IconOf(int screen) => "Ikon/" + Icons[screen];

        public static IReadOnlyList<string> TabsOf(int screen) =>
            screen == Economy && HasStimulus ? EconomyTabs : Tabs[screen];
    }
}
