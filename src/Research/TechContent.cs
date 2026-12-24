using System.Collections.Generic;

namespace GS.Research
{
    public sealed class TechContent
    {
        public TechContent(
            TechRules rules,
            IReadOnlyList<TechBranch> branches,
            IReadOnlyList<TechDefinition> technologies,
            IReadOnlyList<TechFamily> families
        )
        {
            Rules = rules;
            Branches = branches;
            Technologies = technologies;
            Families = families;
        }

        public TechRules Rules { get; }

        public IReadOnlyList<TechBranch> Branches { get; }

        public IReadOnlyList<TechDefinition> Technologies { get; }

        public IReadOnlyList<TechFamily> Families { get; }

        public IReadOnlyDictionary<string, ISet<string>> StartGroups { get; set; } =
            new Dictionary<string, ISet<string>>();
    }
}
