using System.Linq;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class ProvinceWindow
    {
        private readonly SectionContext _context;
        private readonly SheetWindow _window;
        private string _province = string.Empty;

        public ProvinceWindow(Transform parent, SectionContext context)
        {
            _context = context;
            _window = new SheetWindow(parent, true);
        }

        public bool IsOpen => _window.IsOpen;

        public void Open(string provinceId)
        {
            _province = provinceId;
            _window.Open("provinsi", ProvinceNames.Label(provinceId));
            _window.Rewind();
            Refresh();
        }

        public void Hide() => _window.Hide();

        public void Refresh()
        {
            if (!IsOpen)
            {
                return;
            }

            _window.Clear();
            var spec = new ChartSpec("Stabilitas sejak 2000", ChartUnit.Percent);
            var series = ChartData.Series(_context, ChartKeys.Province(_province), "Stabilitas");
            LineChart.Add(_window.Body, spec, new[] { series });
            if (_context.Sim.ProvincesOf(_context.Player).Contains(_province))
            {
                Focus();
                Integration();
            }
        }

        private void Focus()
        {
            SectionKit.Heading(_window.Body, "Fokus provinsi");
            string current = _context.Sim.ReadProvinceFocus(_province) ?? string.Empty;
            foreach (string recipe in _context.Sim.ReadFocusRecipes().Take(7))
            {
                Choice(
                    "infrastruktur",
                    recipe,
                    current == recipe,
                    () => _context.Sim.SetProvinceFocus(_context.Player, _province, recipe)
                );
            }
        }

        private void Integration()
        {
            SectionKit.Heading(_window.Body, "Integrasi");
            string current = _context.Sim.ReadProvinceIntegration(_province);
            foreach (string policy in _context.Sim.ReadIntegrationPolicies())
            {
                Choice(
                    "bendera",
                    policy,
                    current == policy,
                    () => _context.Sim.SetProvinceIntegration(_context.Player, _province, policy)
                );
            }
        }

        private void Choice(string icon, string id, bool isChosen, System.Func<bool> apply)
        {
            string line = isChosen ? "Sedang berlaku" : "Pilih untuk provinsi ini";
            double money = _context.Sim.IntegrationMoney(id);
            if (money > 0.0)
            {
                line += " · " + MoneyText.Cost(_context, money) + "/tahun";
            }

            var spec = new ActionSpec(icon, ChartData.Name(id), line);
            if (!isChosen)
            {
                spec.Run = () =>
                {
                    apply();
                    Refresh();
                };
            }

            ActionRow.Add(_window.Body, spec);
        }
    }
}
