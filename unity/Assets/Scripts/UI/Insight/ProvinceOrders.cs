using System;
using System.Collections.Generic;
using System.Linq;
using GS.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class ProvinceOrders
    {
        private readonly SectionContext _context;
        private readonly IReadOnlyList<FocusOption> _options;
        private readonly TileGrid _focus;
        private readonly Text _focusLine;
        private readonly ChoiceStrip _unity;
        private readonly Text _unityLine;
        private readonly string _province;

        public ProvinceOrders(RectTransform column, SectionContext context, ProvinceCard card)
        {
            _context = context;
            _province = card.ProvinceId;
            if (!card.IsOccupied)
            {
                SectionKit.Heading(column, "Fokus provinsi");
                _options = context.Sim.ReadFocusOptions();
                _focus = new TileGrid(column, _options.Select(item => item.FocusId).ToList(), SetFocus);
                _focusLine = SectionKit.Note(column, string.Empty);
            }

            if (card.CanIntegrate)
            {
                SectionKit.Heading(column, "Cara menyatukan");
                var names = context.Sim.ReadIntegrationPolicies().Select(id => (id, ChartData.Name(id))).ToList();
                _unity = new ChoiceStrip(column, names, SetPolicy);
                _unityLine = SectionKit.Note(column, string.Empty);
            }
        }

        public void Show(ProvinceCard card)
        {
            if (_focus != null)
            {
                _focus.Show(card.FocusId);
                _focusLine.text = Effect(card.FocusId);
            }

            if (_unity != null && !_context.Session.IsBusy)
            {
                string policy = _context.Sim.ReadProvinceIntegration(_province) ?? string.Empty;
                _unity.Show(policy, true);
                double money = _context.Sim.IntegrationMoney(policy);
                _unityLine.text = money > 0.0 ? MoneyText.Cost(_context, money) + " setahun" : "Tanpa biaya tahunan";
            }
        }

        private string Effect(string focusId)
        {
            FocusOption option = _options.FirstOrDefault(item => item.FocusId == focusId);
            var parts = option
                ?.Production.OrderByDescending(item => item.Value)
                .Select(item => InsightRules.NameOf(item.Key) + " " + Change(item.Value - 1.0));
            return parts == null ? "Belum ada fokus" : string.Join(" · ", parts);
        }

        private static string Change(double share) => ChartFormat.Signed(ChartUnit.Percent, share) + "%";

        private void SetFocus(string focusId) =>
            Give(() => _context.Sim.SetProvinceFocus(_context.Player, _province, focusId));

        private void SetPolicy(string policyId) =>
            Give(() => _context.Sim.SetProvinceIntegration(_context.Player, _province, policyId));

        private void Give(Func<bool> order)
        {
            if (!_context.Session.IsBusy && order())
            {
                _context.Session.Insight.Forget();
                _context.Refresh();
            }
        }
    }
}
