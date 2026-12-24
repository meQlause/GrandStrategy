using System;
using System.Collections.Generic;
using System.Linq;
using GS.Sim;
using GS.Unity.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class ProvincesView : IInsightView
    {
        private const int Most = 8;

        private readonly SectionContext _context;
        private readonly InsightTable _table;

        public ProvincesView(RectTransform column, SectionContext context)
        {
            _context = context;
            SectionKit.Heading(column, "Provinsi");
            _table = new InsightTable(
                column,
                "Ketuk untuk membuka",
                ("Penduduk", 0.36f),
                ("Kemajuan", 0.56f),
                ("Kelas", 0.8f)
            );
        }

        public void Show(NationCard card)
        {
            InsightBook book = _context.Session.Insight;
            IEnumerable<ProvinceCard> cards = book.ProvincesOf(card.CountryId)
                .Select(book.Province)
                .Where(item => item != null)
                .OrderByDescending(ProgressScale.Level)
                .Take(Most);
            _table.Show(cards.Select(Line).ToList());
        }

        private TableLine Line(ProvinceCard card)
        {
            double level = ProgressScale.Level(card);
            string id = card.ProvinceId;
            ProgressClass kind = ProgressScale.Classes[ProgressScale.ClassOf(level)];
            bool isRestless = card.Separatism >= card.SeparatismAlarm;
            return new TableLine(
                ProvinceNames.Label(id),
                new TableCell(InsightRules.People(card.People)),
                new TableCell(Math.Floor(level * 100.0).ToString("0"), level),
                new TableCell(isRestless ? "Rawan" : kind.name, null, isRestless ? UiPalette.Bad : UiPalette.Muted)
            )
            {
                Icon = "provinsi",
                Open = () => _context.OpenProvince?.Invoke(id),
            };
        }
    }
}
