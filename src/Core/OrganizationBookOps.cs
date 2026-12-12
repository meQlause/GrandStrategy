using System;
using System.Collections.Generic;
using System.Linq;
using Book = GS.Core.OrganizationBook;

namespace GS.Core
{
    internal static class OrganizationBookOps
    {
        public static void SeedInitial(OrganizationRules rules, List<Organization> target)
        {
            foreach (InitialOrganizationRule item in rules.Initial)
            {
                var seeded = new Organization(item.OrganizationId, item.Name, item.TypeId, item.FoundedYear);
                foreach (string member in item.Members)
                {
                    seeded.AddMember(member);
                }

                target.Add(seeded);
            }
        }

        public static void CopyOrganization(Organization source, List<Organization> target, ISet<string>? activeIds)
        {
            Organization cloned = source.Clone();
            if (activeIds != null)
            {
                foreach (string member in cloned.Members.Where(id => !activeIds.Contains(id)).ToList())
                {
                    cloned.RemoveMember(member);
                }
            }

            target.Add(cloned);
        }

        public static double DuesShare(Book book, string countryId)
        {
            IReadOnlyList<Organization> orgs = book.All;
            if (!book.Rules.IsActive || orgs.Count == 0)
            {
                return 0.0;
            }

            double rate = 0.0;
            for (int index = 0; index < orgs.Count; index++)
            {
                if (orgs[index].Contains(countryId))
                {
                    rate += book.Rules.TypeOf(orgs[index].TypeId)?.DuesShare ?? 0.0;
                }
            }

            return rate;
        }

        public static (double Link, double Tariff) Discounts(Book book, string first, string second)
        {
            IReadOnlyList<Organization> orgs = book.All;
            if (first == second || orgs.Count == 0)
            {
                return (0.0, 0.0);
            }

            double bestLink = 0.0;
            double bestTariff = 0.0;
            for (int index = 0; index < orgs.Count; index++)
            {
                Organization org = orgs[index];
                bool shared = org.Contains(first) && org.Contains(second);
                OrganizationTypeRule? type = shared ? book.Rules.TypeOf(org.TypeId) : null;
                if (type != null)
                {
                    bestLink = Math.Max(bestLink, type.TradeLinkDiscount);
                    bestTariff = Math.Max(bestTariff, type.TradeTariffDiscount);
                }
            }

            return (bestLink, bestTariff);
        }

        public static bool HasSharedDefense(Book book, string first, string second)
        {
            IReadOnlyList<Organization> orgs = book.All;
            if (first == second || orgs.Count == 0)
            {
                return false;
            }

            for (int index = 0; index < orgs.Count; index++)
            {
                Organization org = orgs[index];
                if (org.Contains(first) && org.Contains(second) && book.Rules.TypeOf(org.TypeId)?.SharedDefense == true)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
