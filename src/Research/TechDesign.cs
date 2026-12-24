using System;
using System.Collections.Generic;

namespace GS.Research
{
    public sealed class TechDesign
    {
        public TechDesign(
            IReadOnlyList<string> axes,
            IReadOnlyList<TechDirection> directions,
            IReadOnlyList<TechEffect> effects
        )
        {
            Axes = axes;
            Directions = directions;
            Effects = effects;
        }

        public static TechDesign None { get; } =
            new TechDesign(
                Array.Empty<string>(),
                new[] { new TechDirection("tunggal", string.Empty, new[] { 1.0, 1.0, 1.0 }) },
                Array.Empty<TechEffect>()
            );

        public IReadOnlyList<string> Axes { get; }

        public IReadOnlyList<TechDirection> Directions { get; }

        public IReadOnlyList<TechEffect> Effects { get; }

        public int IndexOf(string directionId)
        {
            for (int index = 0; index < Directions.Count; index++)
            {
                if (Directions[index].DirectionId == directionId)
                {
                    return index;
                }
            }

            return -1;
        }
    }
}
