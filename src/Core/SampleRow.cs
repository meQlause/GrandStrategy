using System.Collections.Generic;

namespace GS.Core
{
    public sealed class SampleRow
    {
        public SampleRow(long week, IReadOnlyList<double> values)
        {
            Week = week;
            Values = values;
        }

        public long Week { get; }

        public IReadOnlyList<double> Values { get; }
    }
}
