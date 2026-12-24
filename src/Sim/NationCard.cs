using System;
using System.Collections.Generic;
using GS.Core;
using GS.Economy;

namespace GS.Sim
{
    public sealed class NationCard
    {
        internal NationCard(string countryId, FinanceReading finance)
        {
            CountryId = countryId;
            Finance = finance;
        }

        public string CountryId { get; }

        public FinanceReading Finance { get; }

        public double DollarScale { get; internal set; } = 1.0;

        public double People { get; internal set; }

        public double Reputation { get; internal set; }

        public double ReputationHalf { get; internal set; }

        public double ReputationWeight { get; internal set; }

        public double Unemployment { get; internal set; }

        public IdentityProfile Identity { get; internal set; } = IdentityProfile.Empty;

        public ProvinceLifeReading Provinces { get; internal set; } = new ProvinceLifeReading();

        public MigrationReading? Migration { get; internal set; }

        public IReadOnlyList<GroupCard> Groups { get; internal set; } = Array.Empty<GroupCard>();

        public IReadOnlyDictionary<string, double> Reserves { get; internal set; } = new Dictionary<string, double>();

        public double LowReserve { get; internal set; }

        public IReadOnlyList<OccupationReading> Occupations { get; internal set; } = Array.Empty<OccupationReading>();
    }
}
