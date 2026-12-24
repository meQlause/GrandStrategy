using System.Collections.Generic;
using System.Linq;

namespace GS.Sim
{
    public sealed partial class Simulation
    {
        public IReadOnlyList<TroubleReading> ReadTroubles() =>
            _events?.Troubles() ?? (IReadOnlyList<TroubleReading>)new List<TroubleReading>();

        public IReadOnlyList<CollapseReading> ReadUnrest() => _collapse.Restless();

        public IReadOnlyList<string> ReadDebtCrises() =>
            _models
                .LiveCountries()
                .Select(country => country.CountryId)
                .Where(id => _models.Finance.IsInCrisis(id))
                .ToList();

        public IReadOnlyList<MigrationFlow> ReadRefugees() => _flows.Flows.Where(flow => flow.IsRefugee).ToList();

        public IReadOnlyList<string> PickProvinces(string countryId, TroublePull pull, double severity) =>
            TroublePlaces.Pick(_models, countryId, pull, severity);
    }
}
