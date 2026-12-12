using System;

namespace GS.Core
{
    public sealed class YearSpan
    {
        public YearSpan(int minimum, int maximum)
        {
            Minimum = minimum;
            Maximum = maximum;
        }

        public int Minimum { get; }

        public int Maximum { get; }

        public int Pick(SeededRandom random)
        {
            SeededRandom source = random ?? throw new ArgumentNullException(nameof(random));
            return Minimum + (int)(source.NextDouble() * (Maximum - Minimum + 1));
        }
    }
}
