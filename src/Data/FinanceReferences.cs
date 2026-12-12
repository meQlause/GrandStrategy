using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Ids = System.Collections.Generic.ISet<string>;
using Names = System.Collections.Generic.IReadOnlyList<string>;

namespace GS.Data
{
    internal sealed class FinanceReferences
    {
        public FinanceReferences(Ids stocks, Ids recipes, IEnumerable<Country> countries, Names tradable)
        {
            StockIds = stocks;
            RecipeIds = recipes;
            CountryIds = new HashSet<string>(countries.Select(country => country.CountryId));
            Tradable = tradable;
        }

        public ISet<string> StockIds { get; }

        public ISet<string> RecipeIds { get; }

        public ISet<string> CountryIds { get; }

        public Names Tradable { get; }
    }
}
