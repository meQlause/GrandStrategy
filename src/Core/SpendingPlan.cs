using System.Collections.Generic;

namespace GS.Core
{
    public sealed class SpendingPlan
    {
        public SpendingPlan(IReadOnlyList<SpendingCategory> categories, double reserveMonths, double notableDeficit)
        {
            Categories = categories;
            ReserveMonths = reserveMonths;
            NotableDeficit = notableDeficit;
        }

        public IReadOnlyList<SpendingCategory> Categories { get; }

        public double ReserveMonths { get; }

        public double NotableDeficit { get; }

        public PurchaseRules Purchases { get; private set; } = PurchaseRules.None;

        public SpendingPlan WithPurchases(PurchaseRules purchases) =>
            new SpendingPlan(Categories, ReserveMonths, NotableDeficit) { Purchases = purchases ?? PurchaseRules.None };
    }
}
