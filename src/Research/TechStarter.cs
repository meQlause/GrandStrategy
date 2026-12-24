using System;
using System.Collections.Generic;
using System.Linq;

namespace GS.Research
{
    public sealed class TechStarter
    {
        private readonly TechEngine _engine;
        private readonly TechContent _content;

        public TechStarter(TechEngine engine, TechContent content)
        {
            _engine = engine;
            _content = content;
        }

        public void Begin(ResearchState holder, string countryId, double income)
        {
            ResearchState owner = holder ?? throw new ArgumentNullException(nameof(holder));
            var start = new HashSet<int>();
            foreach (TechNode node in _engine.Tree.Nodes.Where(item => Has(item.Definition.Start, countryId, income)))
            {
                Close(node.Index, start);
            }

            foreach (int index in start.OrderBy(item => item))
            {
                _engine.Learn(owner, index, TechDesigner.Pick(owner, _engine.Tree.Nodes[index]));
            }

            owner.Tech!.MarkStart();
        }

        public void Inherit(ResearchState child, ResearchState parent, double fraction)
        {
            TechState source = (parent ?? throw new ArgumentNullException(nameof(parent))).Tech!;
            ResearchState heir = child ?? throw new ArgumentNullException(nameof(child));
            int left = (int)(source.KnownCount * fraction);
            for (int index = 0; index < source.Size && left > 0; index++)
            {
                if (source.Knows(index))
                {
                    _engine.Learn(heir, index, source.DesignOf(index));
                    left--;
                }
            }

            heir.Tech!.AddTotal(source.Total * fraction);
            heir.Tech!.TakeStart(source);
        }

        private bool Has(TechStart? start, string countryId, double income)
        {
            if (start == null)
            {
                return false;
            }

            bool isMember =
                _content.StartGroups.TryGetValue(start.GroupId, out ISet<string>? group) && group.Contains(countryId);
            return isMember || income >= start.Income;
        }

        private void Close(int index, HashSet<int> start)
        {
            if (!start.Add(index))
            {
                return;
            }

            foreach (IReadOnlyList<int> group in _engine.Tree.Nodes[index].Needs)
            {
                Close(group.Min(), start);
            }
        }
    }
}
