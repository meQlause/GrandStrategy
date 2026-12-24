using GS.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal static class LegacyHero
    {
        private const float Height = 92f;
        private const int FirstYear = 2000;

        public static void Add(
            RectTransform column,
            SectionContext context,
            (LegacyScore Score, int Place) own,
            int year
        )
        {
            RectTransform block = SectionKit.Block(column, "Hero", Height);
            RectTransform well = SectionKit.Well(block, new Vector4(0f, 0f, 1f, 1f), new Vector4(0f, 6f, 0f, 0f));
            Image medal = LeverArt.Piece(well, "medali");
            var left = new Vector4(0f, 0.5f, 0f, 0.5f);
            UiPlace.Set(medal.rectTransform, left, new Vector4(12f, -33f, 78f, 33f));
            Text rank = LeverArt.Write(medal.transform, "#" + own.Place, 21f, new Vector4(10f, 0f, -10f, 0f));
            rank.resizeTextMaxSize = rank.fontSize;
            rank.resizeTextMinSize = UiMetrics.Font(12f);
            rank.resizeTextForBestFit = true;
            rank.alignment = TextAnchor.MiddleCenter;
            rank.font = UiFactory.FontOf(UiFontRole.Title);
            rank.color = UiPalette.BronzeLight;
            Text title = LeverArt.Write(well, Title(context, own.Place), 20f, new Vector4(94f, 38f, -12f, -10f));
            title.font = UiFactory.FontOf(UiFontRole.Title);
            title.color = UiPalette.BronzeLight;
            LeverArt.Write(well, Line(own.Score, year), 13f, new Vector4(94f, 12f, -12f, -46f)).color = UiPalette.Text;
        }

        private static string Title(SectionContext context, int place)
        {
            string name = context.NameOf(context.Player);
            return place == 1 ? $"{name}, warisan terbesar dunia" : $"{name}, urutan {place} warisan dunia";
        }

        private static string Line(LegacyScore score, int year)
        {
            int span = year - FirstYear + 1;
            string peak =
                score.PeakYears > 0
                    ? $"Memimpin dunia selama {score.PeakYears} dari {span} tahun."
                    : $"Belum pernah memimpin dunia dalam {span} tahun.";
            return $"{peak} Peringkat kekuatan terakhir #{score.Last.Rank}.";
        }
    }
}
