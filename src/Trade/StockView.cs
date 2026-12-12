namespace GS.Trade
{
    public sealed class StockView
    {
        public StockView(double imports, double exports, ReserveView reserve, PriceParts parts)
        {
            Imports = imports;
            Exports = exports;
            Reserve = reserve;
            Parts = parts;
        }

        public double Imports { get; }

        public double Exports { get; }

        public ReserveView Reserve { get; }

        public PriceParts Parts { get; }
    }
}
