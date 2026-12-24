using System.Collections.Generic;
using GS.Core;

namespace GS.Sim
{
    public sealed partial class Simulation
    {
        public double CrisisTrust => _models.Finance.Rules.Lender.Crisis.EnterBelow;

        public double SafeDebtRatio => _models.Finance.Rules.Lender.CleanDebtRatio;

        public IReadOnlyList<EspionageOperationRule> EspionageOperations => _content.Diplomacy.Espionage.Operations;

        public IReadOnlyList<(string Country, double Share)> PartnersOf(string countryId, int count) =>
            _models.Trade.PartnerShares(countryId, count);

        public double EmissionsOf(string countryId) =>
            _models.ById.TryGetValue(countryId, out Country? country)
                ? _models.Climate.CountryEmissions(country, _models)
                : 0.0;

        public EspionageOutcome? EspionageOdds(string actorId, string targetId, string operationId) =>
            EspionageOps.Odds(_models, (actorId, targetId), operationId);
    }
}
