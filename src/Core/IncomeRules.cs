using System;

namespace GS.Core
{
    public sealed class IncomeRules
    {
        public IncomeRules(IncomeShares shares, HouseholdRules household, CollectionRules collection)
        {
            WageShare = (shares ?? throw new ArgumentNullException(nameof(shares))).Wage;
            RetainShare = shares.Retain;
            IdlePayout = shares.Idle;
            Household = household;
            Collection = collection;
        }

        public double WageShare { get; }

        public double RetainShare { get; }

        public double IdlePayout { get; }

        public HouseholdRules Household { get; }

        public CollectionRules Collection { get; }
    }
}
