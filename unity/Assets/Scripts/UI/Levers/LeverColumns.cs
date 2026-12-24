using UnityEngine;

namespace GS.Unity.UI
{
    internal static class LeverColumns
    {
        private static readonly string[] ReserveGoods = { "pangan", "energi", "mineral", "barang_industri", "cip" };

        private static readonly string[] BanGoods = { "mineral", "barang_industri", "cip" };

        public static void Rows(RectTransform column, SectionContext context, params string[] targets)
        {
            if (context.Country != context.Player)
            {
                SectionKit.Note(column, "Tuas hanya untuk negaramu sendiri.");
                return;
            }

            foreach (string target in targets)
            {
                NotchRow.Add(column, context, target);
            }
        }

        public static void Reserves(RectTransform column, SectionContext context)
        {
            SectionKit.Heading(column, "Target cadangan");
            GemTable.Add(column, context, "reserve:", ReserveGoods);
        }

        public static void Tariffs(RectTransform column, SectionContext context)
        {
            SectionKit.Heading(column, "Tarif impor");
            GemTable.Add(column, context, "tariff:", ReserveGoods);
            SectionKit.Heading(column, "Larangan ekspor");
            GemTable.Add(column, context, "ban:", BanGoods);
        }
    }
}
