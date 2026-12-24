using System;
using System.Collections.Generic;
using System.Linq;
using GS.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class ProvinceView
    {
        private const int MostSiblings = 5;

        private readonly SectionContext _context;
        private readonly Text _place;
        private readonly ProgressHero _hero;
        private readonly FactBoxes _facts;
        private readonly ProgressMeters _meters;
        private readonly ProvinceState _state;
        private readonly ProvinceOrders _orders;

        public ProvinceView(RectTransform column, SectionContext context, ProvinceCard card, Action<string> onOpen)
        {
            _context = context;
            Siblings(column, card, onOpen);
            _place = SectionKit.Note(column, string.Empty);
            HudUi.Size(_place.transform.parent.gameObject, -1f, UiMetrics.Units(20f));
            _hero = new ProgressHero(column);
            _facts = new FactBoxes(column, "Penduduk", "Per orang", "Output");
            _meters = new ProgressMeters(column);
            if (card.ControllerId == context.Player)
            {
                _orders = new ProvinceOrders(column, context, card);
            }

            _state = new ProvinceState(column);
            History(column, card.ProvinceId);
        }

        public void Show(ProvinceCard card)
        {
            _place.text = Place(card);
            _hero.Show(ProgressScale.Level(card));
            _facts.Show(0, InsightRules.People(card.People), Part(card, item => item.People) + " negara");
            _facts.Show(1, MoneyText.Short(card.IncomePerPerson), "setahun");
            _facts.Show(2, MoneyText.Short(card.Output), Part(card, item => item.Output) + " negara");
            _meters.Show(card);
            _orders?.Show(card);
            _state.Show(card);
        }

        private string Place(ProvinceCard card)
        {
            string coast = card.IsCoastal ? " · pesisir" : string.Empty;
            string land = InsightRules.NameOf(card.Terrain) + coast + " · " + InsightRules.NameOf(card.Latitude);
            string holder = _context.NameOf(card.OwnerId);
            return card.IsOccupied ? $"{holder}, diduduki {_context.NameOf(card.ControllerId)}" : $"{holder} · {land}";
        }

        private string Part(ProvinceCard card, Func<ProvinceCard, double> read)
        {
            double whole = _context
                .Session.Insight.ProvincesOf(card.OwnerId)
                .Select(_context.Session.Insight.Province)
                .Where(item => item != null)
                .Sum(read);
            return ChartFormat.Value(ChartUnit.Percent, whole > 0.0 ? read(card) / whole : 0.0);
        }

        private void Siblings(RectTransform column, ProvinceCard card, Action<string> onOpen)
        {
            IReadOnlyList<string> held = _context.Session.Insight.ProvincesOf(card.OwnerId);
            if (held.Count < 2 || held.Count > MostSiblings)
            {
                return;
            }

            var names = held.Select(id => (id, ProvinceNames.Label(id))).ToList();
            new ChoiceStrip(column, names, onOpen).Show(card.ProvinceId, true);
        }

        private void History(RectTransform column, string provinceId)
        {
            ChartSeries series = ChartData.Series(_context, ChartKeys.Province(provinceId), "Ketenangan");
            if (series.Points.Count > 1 && series.Points.Any(point => point.Value < 1.0))
            {
                LineChart.Add(column, new ChartSpec("Ketenangan sejak 2000", ChartUnit.Percent), new[] { series });
            }
        }
    }
}
