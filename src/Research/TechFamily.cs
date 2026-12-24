using System;
using System.Collections.Generic;

namespace GS.Research
{
    public sealed class TechFamily
    {
        public TechFamily(string id, TechPlace place, IReadOnlyList<TechName> names, TechDesign design)
        {
            FamilyId = id;
            Place = place;
            Names = names;
            Design = design;
        }

        public string FamilyId { get; }

        public TechPlace Place { get; }

        public IReadOnlyList<TechName> Names { get; }

        public TechDesign Design { get; }

        public IReadOnlyList<IReadOnlyList<string>> Needs { get; set; } = Array.Empty<IReadOnlyList<string>>();

        public bool IsVisible { get; set; }
    }
}
