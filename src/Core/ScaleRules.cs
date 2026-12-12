namespace GS.Core
{
    public sealed class ScaleRules
    {
        public ScaleRules(int activeTrade, ThinkRules think, CoarseRules coarse, HistoryRules history)
        {
            ActiveTrade = activeTrade;
            Think = think;
            Coarse = coarse;
            History = history;
        }

        public int ActiveTrade { get; }

        public int ActiveCoastal { get; private set; } = 4;

        public ThinkRules Think { get; }

        public CoarseRules Coarse { get; }

        public HistoryRules History { get; }

        public ScaleRules WithActiveCoastal(int count)
        {
            return new ScaleRules(ActiveTrade, Think, Coarse, History) { ActiveCoastal = count };
        }
    }
}
