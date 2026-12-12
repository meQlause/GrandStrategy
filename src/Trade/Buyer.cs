namespace GS.Trade
{
    internal sealed class Buyer
    {
        public Buyer(Participant who, double want)
        {
            Who = who;
            Want = want;
        }

        public Participant Who { get; }

        public double Want { get; set; }
    }
}
