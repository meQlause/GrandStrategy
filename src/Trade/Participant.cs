using System;
using System.Collections.Generic;
using GS.Core;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Trade
{
    public sealed class Participant
    {
        private static readonly Amounts NoOrders = new Dictionary<string, double>();

        public Participant(string id, StockLedger ledger, Amounts stance, double level)
        {
            CountryId = id;
            Ledger = ledger ?? throw new ArgumentNullException(nameof(ledger));
            Stance = stance ?? throw new ArgumentNullException(nameof(stance));
            Level = level;
            TradeAccess = 1.0;
            HasSanctions = CheckSanctions(stance);
        }

        private Participant(Participant source)
        {
            CountryId = source.CountryId;
            Ledger = source.Ledger;
            Stance = source.Stance;
            Level = source.Level;
            TradeAccess = source.TradeAccess;
            HasSanctions = source.HasSanctions;
            Identity = source.Identity;
            Orders = source.Orders;
            Output = source.Output;
        }

        public string CountryId { get; }

        public StockLedger Ledger { get; private set; }

        public Amounts Stance { get; }

        public double Level { get; }

        public double TradeAccess { get; private set; }

        public bool HasSanctions { get; }

        public IdentityProfile Identity { get; private set; } = IdentityProfile.Empty;

        public Amounts Orders { get; private set; } = NoOrders;

        public double Output { get; private set; }

        public void SetOrders(TradeFlow flow)
        {
            TradeFlow found = flow ?? throw new ArgumentNullException(nameof(flow));
            Orders = found.Orders;
            Output = found.Output;
        }

        public void SetIdentity(IdentityProfile identity)
        {
            Identity = identity ?? throw new ArgumentNullException(nameof(identity));
        }

        public Participant Fresh()
        {
            var fresh = new Participant(this) { Ledger = Ledger.Clone() };
            return fresh;
        }

        public void ResetFrom(Participant source, double access)
        {
            Participant checkedSource = source ?? throw new ArgumentNullException(nameof(source));
            Ledger.CopyFrom(checkedSource.Ledger);
            TradeAccess = access;
            Identity = checkedSource.Identity;
        }

        public Participant WithTradeAccess(double access)
        {
            return new Participant(this) { TradeAccess = access };
        }

        public double Lever(string key)
        {
            return Stance.TryGetValue(key, out double value) ? value : 0.0;
        }

        private static bool CheckSanctions(Amounts stance)
        {
            foreach (KeyValuePair<string, double> item in stance)
            {
                if (item.Value > 0.5 && item.Key.StartsWith(TradeKeys.Sanction, StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
