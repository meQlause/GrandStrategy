using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Core;
using Newtonsoft.Json.Linq;
using TypeMap = System.Collections.Generic.Dictionary<string, GS.Core.OrganizationTypeRule>;
using TypeRule = GS.Core.OrganizationTypeRule;
using WordList = System.Collections.Generic.IReadOnlyList<string>;

namespace GS.Data
{
    internal static class OrganizationLoader
    {
        private const string Owner = "organizations";

        public static OrganizationRules Load(JToken section)
        {
            int maxTotal = ContentCheck.Count(section, "maxTotal", Owner);
            int maxPerCountry = ContentCheck.Count(section, "maxPerCountry", Owner);
            int cooldown = ContentCheck.Count(section, "actionCooldownYears", Owner);
            List<OrganizationTypeRule> types = LoadTypes(section);
            var typeMap = types.ToDictionary(item => item.TypeId);
            ProceduralNamingRules naming = LoadNaming(section, typeMap.Keys);
            List<InitialOrganizationRule> initial = LoadInitial(section, typeMap);
            return new OrganizationRules(maxTotal, maxPerCountry, cooldown, types)
                .WithNaming(naming)
                .WithInitial(initial)
                .WithOverstretch(LoadOverstretch(section));
        }

        private static DiplomacyOverstretchRules LoadOverstretch(JToken section)
        {
            JToken? over = section["overstretch"];
            if (over == null)
            {
                return DiplomacyOverstretchRules.None;
            }

            int freeAllies = (int)DiplomacyLoader.NonNegative(over, "freeAllies", "overstretch");
            double capital = DiplomacyLoader.NonNegative(over, "capitalPerExtraAlly", "overstretch");
            double dues = ContentCheck.Rate(over, "duesPerExtraAlly", "overstretch");
            return new DiplomacyOverstretchRules(freeAllies, capital, dues);
        }

        private static List<OrganizationTypeRule> LoadTypes(JToken section)
        {
            var types = new List<OrganizationTypeRule>();
            var seen = new HashSet<string>();
            foreach (JToken item in ContentCheck.Items(section, "types"))
            {
                string id = ContentCheck.Text(item, "id", Owner);
                ContentCheck.Unique(seen, id, "organization type");
                types.Add(ReadType(item, id));
            }

            if (types.Count == 0)
            {
                throw new InvalidDataException(Owner + " needs at least one entry in 'types'");
            }

            return types;
        }

        private static OrganizationTypeRule ReadType(JToken item, string id)
        {
            int minMembers = ContentCheck.Count(item, "minMembers", id);
            int maxMembers = ContentCheck.Count(item, "maxMembers", id);
            if (minMembers < 2 || maxMembers < minMembers)
            {
                throw new InvalidDataException(id + " needs 2 <= minMembers <= maxMembers");
            }

            double minRelation = DiplomacyLoader.Relation(item, "minRelation", id);
            double createCost = DiplomacyLoader.NonNegative(item, "createCost", id);
            double joinCost = DiplomacyLoader.NonNegative(item, "joinCost", id);
            double leaveCost = DiplomacyLoader.NonNegative(item, "leaveCost", id);
            bool? sharedFlag = item.Value<bool?>("sharedDefense");
            bool sharedDefense = sharedFlag ?? throw new InvalidDataException(id + " needs a boolean 'sharedDefense'");
            double linkDiscount = ContentCheck.Fraction(item, "tradeLinkDiscount", id);
            double tariffDiscount = ContentCheck.Fraction(item, "tradeTariffDiscount", id);
            double researchBonus = ContentCheck.Fraction(item, "researchBonus", id);
            OrganizationTypeRule baseType = new OrganizationTypeRule(id, minMembers, maxMembers, minRelation)
                .WithCosts(createCost, joinCost, leaveCost)
                .WithEffects(sharedDefense, linkDiscount, tariffDiscount, researchBonus);
            return ReadMembership(item, id, baseType, researchBonus);
        }

        private static TypeRule ReadMembership(JToken item, string id, TypeRule rule, double bonus)
        {
            double dues = ContentCheck.Rate(item, "duesShare", id);
            double research = item.Value<double?>("researchMultiplier") ?? (1.0 + bonus);
            double defense = item.Value<double?>("defenseMultiplier") ?? 1.0;
            if (research < 0.0 || defense < 0.0)
            {
                throw new InvalidDataException(id + " needs non-negative multipliers");
            }

            double stability = item.Value<double?>("stabilityAddend") ?? 0.0;
            double sovereignty = DiplomacyLoader.OptionalNonNegative(item, "sovereigntyCapitalPenalty", id);
            return rule.WithMembership(dues, research, defense, stability).WithSovereignty(sovereignty);
        }

        private static ProceduralNamingRules LoadNaming(JToken section, IEnumerable<string> typeIds)
        {
            JToken? namingToken = section["proceduralNaming"];
            JToken naming = namingToken ?? throw new InvalidDataException(Owner + " needs 'proceduralNaming'");
            JToken? prefixesToken = naming["prefixesByType"];
            JToken prefixesSection =
                prefixesToken ?? throw new InvalidDataException("proceduralNaming needs 'prefixesByType'");
            var knownTypes = new HashSet<string>(typeIds);
            var prefixes = new Dictionary<string, WordList>();
            foreach (JProperty property in prefixesSection.Children<JProperty>())
            {
                ContentCheck.Known(knownTypes, property.Name, "prefixesByType");
                prefixes[property.Name] = ReadWords(property.Value, "prefixesByType " + property.Name, true);
            }

            string? missing = knownTypes.FirstOrDefault(typeId => !prefixes.ContainsKey(typeId));
            if (missing != null)
            {
                throw new InvalidDataException("prefixesByType missing prefixes for '" + missing + "'");
            }

            List<string> descriptors = ReadWords(naming["descriptors"], "proceduralNaming descriptors", true);
            List<string> suffixes = ReadWords(naming["suffixes"], "proceduralNaming suffixes", false);
            return new ProceduralNamingRules(prefixes, descriptors, suffixes);
        }

        private static List<InitialOrganizationRule> LoadInitial(JToken section, TypeMap types)
        {
            var list = new List<InitialOrganizationRule>();
            var seen = new HashSet<string>();
            foreach (JToken item in ContentCheck.Items(section, "initial"))
            {
                string id = ContentCheck.Text(item, "id", "initial organization");
                ContentCheck.Unique(seen, id, "initial organization");
                string name = ContentCheck.Text(item, "name", id);
                string typeId = ContentCheck.Text(item, "typeId", id);
                if (!types.TryGetValue(typeId, out OrganizationTypeRule? type))
                {
                    throw new InvalidDataException(id + " references unknown organization type '" + typeId + "'");
                }

                int founded = ContentCheck.Count(item, "foundedYear", id);
                List<string> members = ReadWords(item["members"], id + " members", true);
                if (members.Count < type.MinMembers || members.Count > type.MaxMembers)
                {
                    throw new InvalidDataException(id + " member count outside type bounds");
                }

                list.Add(new InitialOrganizationRule(id, name, typeId, founded).WithMembers(members));
            }

            return list;
        }

        private static List<string> ReadWords(JToken? token, string owner, bool requireAny)
        {
            var words = new List<string>();
            if (token != null)
            {
                foreach (JToken item in token.Children())
                {
                    string? word = item.Value<string>();
                    if (string.IsNullOrWhiteSpace(word))
                    {
                        throw new InvalidDataException(owner + " cannot contain empty text");
                    }

                    words.Add(word);
                }
            }

            if (requireAny && words.Count == 0)
            {
                throw new InvalidDataException(owner + " needs at least one entry");
            }

            return words;
        }
    }
}
