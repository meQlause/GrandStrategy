using System.Collections.Generic;
using GS.Core;
using GS.Land;

namespace GS.Unity.Map
{
    internal sealed class LandSeats
    {
        private readonly List<ProvinceSeat> _list = new List<ProvinceSeat>();
        private readonly Dictionary<string, int> _index = new Dictionary<string, int>();

        public LandSeats(WarGrid grid, WorldIdTable table, List<Country> countries)
        {
            Cells = new ushort[grid.Width * grid.Height];
            var layout = new ProvinceLayout(grid, table, countries);
            foreach (Country country in countries)
            {
                foreach (Province province in country.Provinces)
                {
                    _index[province.ProvinceId] = _list.Count;
                    _list.Add(new ProvinceSeat(province.ProvinceId, country.CountryId, province.PopulationShare));
                    foreach (int cell in layout.CellsOf(province.ProvinceId))
                    {
                        Cells[cell] = (ushort)_list.Count;
                    }
                }
            }
        }

        public ushort[] Cells { get; }
        public IReadOnlyList<ProvinceSeat> List => _list;

        public bool TryFind(string provinceId, out int seat) => _index.TryGetValue(provinceId, out seat);
    }
}
