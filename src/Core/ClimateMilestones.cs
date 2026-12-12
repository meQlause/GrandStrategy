using System;
using System.Collections.Generic;

namespace GS.Core
{
    public sealed class ClimateMilestones
    {
        public ClimateMilestones(IReadOnlyList<double> temperatures, IReadOnlyList<double> seaLevels)
        {
            Temperatures = temperatures ?? throw new ArgumentNullException(nameof(temperatures));
            SeaLevels = seaLevels ?? throw new ArgumentNullException(nameof(seaLevels));
        }

        public static ClimateMilestones None { get; } =
            new ClimateMilestones(Array.Empty<double>(), Array.Empty<double>());

        public IReadOnlyList<double> Temperatures { get; }

        public IReadOnlyList<double> SeaLevels { get; }
    }
}
