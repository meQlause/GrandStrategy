using System.Collections.Generic;
using System.Linq;
using Shares = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Core
{
    public sealed class ExchangeRules
    {
        public ExchangeRules(string stockId, int partners, double tariffDrag, Shares openness)
        {
            StockId = stockId;
            Partners = partners;
            TariffDrag = tariffDrag;
            Openness = openness;
        }

        public static ExchangeRules None { get; } =
            new ExchangeRules(string.Empty, 0, 0.0, new Dictionary<string, double>());

        public string StockId { get; }

        public int Partners { get; }

        public double TariffDrag { get; }

        public Shares Openness { get; }

        public IReadOnlyDictionary<string, string> Offers { get; private set; } = new Dictionary<string, string>();

        public bool IsActive => Partners > 0;

        public ExchangeRules WithOffers(IReadOnlyDictionary<string, string> offers) =>
            new ExchangeRules(StockId, Partners, TariffDrag, Openness) { Offers = offers };

        public string Offer(string countryId) =>
            Offers.TryGetValue(countryId, out string? stockId) ? stockId : StockId;

        public double Share(string countryId) =>
            Openness.TryGetValue(countryId, out double share) ? share : Openness.Values.DefaultIfEmpty(0.0).Average();
    }
}
