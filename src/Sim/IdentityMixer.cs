using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Flows = System.Collections.Generic.IReadOnlyList<GS.Sim.MigrationFlow>;
using Nodes = System.Collections.Generic.IReadOnlyList<GS.Sim.MigrationNode>;
using Population = System.Collections.Generic.IReadOnlyDictionary<string, double>;
using ReadShares = System.Collections.Generic.IReadOnlyDictionary<string, double>;
using Selector = System.Func<GS.Core.IdentityProfile, System.Collections.Generic.IReadOnlyDictionary<string, double>>;
using Shares = System.Collections.Generic.Dictionary<string, double>;

namespace GS.Sim
{
    internal static class IdentityMixer
    {
        public static void Apply(Nodes nodes, Flows flows, Population population, string populationStockId)
        {
            var profiles = nodes.ToDictionary(item => item.CountryId, item => item.Identity);
            var ethnic = Counts(nodes, population, profile => profile.Ethnicity);
            var religions = Counts(nodes, population, profile => profile.Religion);
            var ancestry = Counts(nodes, population, profile => profile.Ancestry);
            foreach (MigrationFlow flow in flows)
            {
                IdentityProfile source = profiles[flow.Origin];
                Transfer(ethnic, flow, source.Ethnicity);
                Transfer(religions, flow, source.Religion);
                Transfer(ancestry, flow, source.Ancestry);
            }

            foreach (MigrationNode node in nodes)
            {
                double people = node.Ledger.Get(populationStockId);
                Shares countryEthnic = ethnic[node.CountryId];
                Shares countryReligions = religions[node.CountryId];
                Shares countryAncestry = ancestry[node.CountryId];
                node.SetIdentity(IdentityProfile.FromCounts(countryEthnic, countryReligions, countryAncestry, people));
            }
        }

        private static Dictionary<string, Shares> Counts(Nodes nodes, Population population, Selector select)
        {
            var result = new Dictionary<string, Shares>();
            foreach (MigrationNode node in nodes)
            {
                result[node.CountryId] = Scale(select(node.Identity), population[node.CountryId]);
            }

            return result;
        }

        private static Shares Scale(ReadShares shares, double population)
        {
            return shares.ToDictionary(item => item.Key, item => item.Value * population);
        }

        private static void Transfer(Dictionary<string, Shares> counts, MigrationFlow flow, ReadShares shares)
        {
            Shift(counts[flow.Origin], shares, -flow.People);
            Shift(counts[flow.Target], shares, flow.People);
        }

        private static void Shift(Shares counts, ReadShares shares, double people)
        {
            foreach (KeyValuePair<string, double> item in shares)
            {
                counts[item.Key] = Math.Max(0.0, counts.GetValueOrDefault(item.Key) + (item.Value * people));
            }
        }
    }
}
