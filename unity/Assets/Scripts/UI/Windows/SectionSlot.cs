namespace GS.Unity.UI
{
    internal readonly struct SectionSlot
    {
        public SectionSlot(int screen, int tab, ColumnSide side, int order = 0)
        {
            Screen = screen;
            Tab = tab;
            Side = side;
            Order = order;
        }

        public int Screen { get; }

        public int Tab { get; }

        public ColumnSide Side { get; }

        public int Order { get; }

        public bool SharesColumn(SectionSlot other) => Screen == other.Screen && Tab == other.Tab && Side == other.Side;
    }
}
