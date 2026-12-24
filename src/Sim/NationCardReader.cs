using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Society;

namespace GS.Sim
{
    internal static class NationCardReader
    {
        public static NationCard? Read(ModelSet models, MigrationReader flows, string countryId)
        {
            if (!models.ById.TryGetValue(countryId, out Country? country) || !models.Finance.Knows(countryId))
            {
                return null;
            }

            SocietyReading society = models.Society.ReadNow(countryId);
            DominanceInfluence? influence = models.Content.Rankings?.Dominance.Influence;
            return new NationCard(countryId, models.Finance.ReadNow(countryId))
            {
                DollarScale = models.Dollars.Now(countryId, 1.0),
                People = country.Ledger.Get(models.Content.World.Population.PopulationStockId),
                Reputation = country.Ledger.Get(influence?.ReputationStock ?? string.Empty),
                ReputationHalf = influence?.ReputationHalf ?? 0.0,
                ReputationWeight = influence?.ReputationWeight ?? 0.0,
                Unemployment = society.Unemployment,
                Identity = country.Identity,
                Provinces = models.Focus?.Life.Reading(countryId) ?? new ProvinceLifeReading(),
                Migration = flows.Read(countryId),
                Groups = Groups(society),
                Reserves = models.Depletion.ReadParts(countryId),
                LowReserve = models.Finance.Rules.Depletion.LowThreshold,
                Occupations = models.War.Occupations().Where(item => Involves(item, countryId)).ToList(),
            };
        }

        private static List<GroupCard> Groups(SocietyReading society) =>
            society
                .Satisfaction.Select(item => Group(society, item.Key, item.Value))
                .OrderByDescending(item => item.Power)
                .ToList();

        private static GroupCard Group(SocietyReading society, string groupId, double satisfaction)
        {
            double share = society.Shares.GetValueOrDefault(groupId);
            return new GroupCard(groupId, share, society.Power.GetValueOrDefault(groupId), satisfaction);
        }

        private static bool Involves(OccupationReading item, string countryId) =>
            item.OccupierId == countryId || item.OccupiedId == countryId;
    }
}
