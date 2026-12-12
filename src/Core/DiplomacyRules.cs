using System;

namespace GS.Core
{
    public sealed class DiplomacyRules
    {
        public DiplomacyRules(BilateralRules bilateral, BalancingRules balancing)
        {
            Bilateral = bilateral ?? throw new ArgumentNullException(nameof(bilateral));
            Balancing = balancing ?? throw new ArgumentNullException(nameof(balancing));
        }

        public static DiplomacyRules None { get; } = new DiplomacyRules(BilateralRules.None, BalancingRules.None);

        public BilateralRules Bilateral { get; }

        public BalancingRules Balancing { get; }

        public OrganizationRules Organizations { get; private set; } = OrganizationRules.None;

        public EspionageRules Espionage { get; private set; } = EspionageRules.None;

        public bool IsActive =>
            Bilateral.IsActive || Balancing.IsActive || Organizations.IsActive || Espionage.IsActive;

        public DiplomacyRules WithSystems(OrganizationRules organizations, EspionageRules espionage)
        {
            OrganizationRules orgs = organizations ?? throw new ArgumentNullException(nameof(organizations));
            EspionageRules esp = espionage ?? throw new ArgumentNullException(nameof(espionage));
            return new DiplomacyRules(Bilateral, Balancing) { Organizations = orgs, Espionage = esp };
        }
    }
}
