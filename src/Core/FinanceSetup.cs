using System.Collections.Generic;

namespace GS.Core
{
    public sealed class FinanceSetup
    {
        public FinanceSetup(FinanceRules rules, IReadOnlyDictionary<string, FiscalPolicy> policies)
        {
            Rules = rules;
            Policies = policies;
        }

        public FinanceRules Rules { get; }

        public IReadOnlyDictionary<string, FiscalPolicy> Policies { get; }
    }
}
