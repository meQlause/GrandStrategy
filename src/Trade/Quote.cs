namespace GS.Trade
{
    internal sealed class Quote
    {
        public Quote(Participant seller, double amount, double ask)
        {
            Seller = seller;
            Remaining = amount;
            Ask = ask;
        }

        public Participant Seller { get; }

        public double Remaining { get; set; }

        public double Ask { get; }
    }
}
