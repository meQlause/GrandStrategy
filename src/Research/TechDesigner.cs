using System;

namespace GS.Research
{
    internal static class TechDesigner
    {
        public static int Pick(ResearchState holder, TechNode node)
        {
            int planned = holder.Tech!.DesignOf(node.Index);
            if (planned >= 0)
            {
                return planned;
            }

            var stream = holder.StreamFor(node.TechId, TechKeys.DesignDraw);
            int count = node.Design.Directions.Count;
            return Math.Min(count - 1, (int)(stream.NextDouble() * count));
        }
    }
}
