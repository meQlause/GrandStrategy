using System.Collections.Generic;
using System.Linq;

namespace GS.Research
{
    public sealed class TechTree
    {
        private readonly Dictionary<string, int> _index;
        private readonly List<int>[] _byBranch;

        internal TechTree(IReadOnlyList<TechBranch> branches, IReadOnlyList<TechNode> nodes)
        {
            Branches = branches;
            Nodes = nodes;
            _index = nodes.ToDictionary(node => node.TechId, node => node.Index);
            _byBranch = branches.Select(_ => new List<int>()).ToArray();
            foreach (TechNode node in nodes)
            {
                _byBranch[node.Branch].Add(node.Index);
            }
        }

        public IReadOnlyList<TechBranch> Branches { get; }

        public IReadOnlyList<TechNode> Nodes { get; }

        public IReadOnlyList<int> InBranch(int branch) => _byBranch[branch];

        public int IndexOf(string techId) => _index.TryGetValue(techId, out int index) ? index : -1;

        public int BranchIndex(string branchId)
        {
            for (int index = 0; index < Branches.Count; index++)
            {
                if (Branches[index].BranchId == branchId)
                {
                    return index;
                }
            }

            return -1;
        }
    }
}
