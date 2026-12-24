namespace GS.Research
{
    internal sealed class TechLuck
    {
        private readonly TechPace _pace;

        public TechLuck(TechPace pace)
        {
            _pace = pace;
        }

        public double Draw(ResearchState holder, TechNode node)
        {
            TechState state = holder.Tech!;
            bool isTarget = state.Target(node.Branch) == node.Index;
            if (isTarget && state.Luck(node.Branch) > 0.0)
            {
                return state.Luck(node.Branch);
            }

            var stream = holder.StreamFor(node.TechId, TechKeys.LuckDraw);
            double leap = stream.NextDouble() < _pace.LeapChance ? _pace.LeapFactor : 1.0;
            double luck = leap * stream.NextRange(1.0 - _pace.Luck, 1.0 + _pace.Luck);
            if (isTarget)
            {
                state.SetLuck(node.Branch, luck);
            }

            return luck;
        }

        public bool IsLeap(ResearchState holder, TechNode node) =>
            holder.StreamFor(node.TechId, TechKeys.LuckDraw).NextDouble() < _pace.LeapChance;
    }
}
