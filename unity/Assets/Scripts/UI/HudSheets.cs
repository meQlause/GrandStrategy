using GS.Unity.Map;
using GS.Unity.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class HudSheets
    {
        private readonly KenapaWindow _kenapa;
        private readonly CompareWindow _compare;
        private readonly AllLeversWindow _levers;
        private readonly CountryWindow _country;
        private readonly ProvinceWindow _province;
        private readonly EventWindow _events;
        private readonly TechWindow _tech;

        public HudSheets(Transform root, HudSheetsSetup setup)
        {
            var own = new SectionContext(setup.Session, setup.Map, setup.Refresh, true);
            var foreign = new SectionContext(setup.Session, setup.Map, setup.Refresh) { OpenProvince = OpenProvince };
            _kenapa = new KenapaWindow(root, own, setup.Readings);
            _compare = new CompareWindow(root, own);
            _levers = new AllLeversWindow(root, own);
            _country = new CountryWindow(root, foreign);
            _province = new ProvinceWindow(root, own);
            _events = new EventWindow(root, own);
            _tech = new TechWindow(root, own);
        }

        public KenapaWindow Kenapa => _kenapa;

        public bool IsAnyOpen =>
            _kenapa.IsOpen
            || _compare.IsOpen
            || _levers.IsOpen
            || _country.IsOpen
            || _province.IsOpen
            || _tech.IsOpen;

        public void OpenEvent() => _events.Reopen();

        public void OpenTech()
        {
            HideAll();
            _tech.Open();
        }

        public void OpenCompare()
        {
            HideAll();
            _compare.Open();
        }

        public void OpenLevers()
        {
            HideAll();
            _levers.Open();
        }

        public void OpenCountry()
        {
            HideAll();
            _country.Open();
        }

        public void OpenProvince(string provinceId) => _province.Open(provinceId);

        public void HideAll()
        {
            _kenapa.Hide();
            _compare.Hide();
            _levers.Hide();
            _country.Hide();
            _province.Hide();
            _tech.Hide();
        }

        public void Refresh()
        {
            if (_kenapa.IsOpen)
            {
                _kenapa.Show(_kenapa.Current);
            }

            if (_compare.IsOpen)
            {
                _compare.Refresh();
            }

            _levers.Refresh();
            _country.Refresh();
            _province.Refresh();
            _tech.Refresh();
            _events.Offer();
        }
    }
}
