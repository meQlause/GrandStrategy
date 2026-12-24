using System;
using System.Collections.Generic;

namespace GS.Research
{
    public sealed class TechDefinition
    {
        public TechDefinition(string id, string name, TechPlace place, double year)
        {
            TechId = id;
            Name = name;
            Place = place;
            Year = year;
        }

        public string TechId { get; }

        public string Name { get; }

        public TechPlace Place { get; }

        public double Year { get; }

        public TechDesign Design { get; set; } = TechDesign.None;

        public IReadOnlyList<IReadOnlyList<string>> Needs { get; set; } = Array.Empty<IReadOnlyList<string>>();

        public TechStart? Start { get; set; }

        public bool IsVisible { get; set; }

        public bool IsDeadEnd { get; set; }

        public bool IsFixed { get; set; } = true;

        public TechDefinition Moved(double year)
        {
            return new TechDefinition(TechId, Name, Place, year)
            {
                Design = Design,
                Needs = Needs,
                Start = Start,
                IsVisible = IsVisible,
                IsDeadEnd = IsDeadEnd,
                IsFixed = IsFixed,
            };
        }
    }
}
