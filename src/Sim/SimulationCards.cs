using System;
using System.Collections.Generic;
using System.Linq;

namespace GS.Sim
{
    public sealed partial class Simulation
    {
        public TechBoard? Tech => _models.Research?.Board;

        public ProvinceCard? ReadProvinceCard(string provinceId) => ProvinceCardReader.Read(_models, provinceId);

        public NationCard? ReadNationCard(string countryId) => NationCardReader.Read(_models, _flows, countryId);

        public IReadOnlyList<FocusOption> ReadFocusOptions() =>
            _content.ProvinceFocus?.Packages.Select(item => new FocusOption(item.FocusId, item.Production)).ToList()
            ?? (IReadOnlyList<FocusOption>)Array.Empty<FocusOption>();
    }
}
