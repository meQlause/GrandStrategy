using System;

namespace GS.Unity.UI
{
    internal enum NationCell
    {
        Bar,
        Relation,
        Trend,
    }

    internal sealed class NationColumn
    {
        public NationColumn(string title, NationCell cell, Func<string, double> read)
        {
            Title = title;
            Cell = cell;
            Read = read;
        }

        public string Title { get; }

        public NationCell Cell { get; }

        public Func<string, double> Read { get; }

        public ChartUnit Unit { get; set; } = ChartUnit.Number;
    }
}
