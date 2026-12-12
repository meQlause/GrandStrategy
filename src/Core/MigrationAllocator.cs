using System;
using System.Collections.Generic;
using System.Linq;

namespace GS.Core
{
    public static class MigrationAllocator
    {
        public static IReadOnlyList<double> Accept(IReadOnlyList<MigrationDemand> demands, double room, double bias)
        {
            IReadOnlyList<MigrationDemand> queue = demands ?? throw new ArgumentNullException(nameof(demands));
            var favoured = queue.Select(item => item.Wanted * (1.0 + (bias * item.Educated))).ToList();
            double total = favoured.Sum();
            double scale = total > room ? Math.Max(0.0, room) / total : 1.0;
            return queue.Select((item, index) => Math.Min(item.Wanted, favoured[index] * scale)).ToList();
        }
    }
}
