using System;
using System.Collections.Generic;
using System.Linq;

namespace GS.Research
{
    public sealed class TechGains
    {
        private readonly TechTree _tree;
        private readonly TechRules _rules;
        private readonly VariantRules _variants;
        private readonly Dictionary<string, int> _channels;

        public TechGains(TechTree tree, TechRules rules, VariantRules variants)
        {
            _tree = tree;
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
            _variants = variants;
            _channels = rules
                .Channels.Select((item, index) => (item.ChannelId, index))
                .ToDictionary(pair => pair.ChannelId, pair => pair.index);
        }

        public IReadOnlyList<TechChannel> Channels => _rules.Channels;

        public void Learn(TechState state, int index, int direction)
        {
            TechState holder = state ?? throw new ArgumentNullException(nameof(state));
            TechNode node = _tree.Nodes[index];
            if (!node.Definition.IsDeadEnd)
            {
                double scale = Tradition(holder, node, direction);
                foreach ((int channel, double points) in PointsOf(node, direction))
                {
                    holder.AddPoints(channel, points * scale);
                }
            }

            holder.Learn(index, direction);
        }

        public IEnumerable<(int Channel, double Points)> PointsOf(TechNode node, int direction)
        {
            TechDesign design = (node ?? throw new ArgumentNullException(nameof(node))).Design;
            TechDirection chosen = design.Directions[direction];
            foreach (TechEffect effect in design.Effects)
            {
                yield return (_channels[effect.ChannelId], effect.Points * chosen.Weights[effect.Axis]);
            }

            if (chosen.Drawback != null)
            {
                yield return (_channels[chosen.Drawback.ChannelId], chosen.Drawback.Points);
            }
        }

        public double Value(TechState state, int channel)
        {
            TechState holder = state ?? throw new ArgumentNullException(nameof(state));
            TechChannel rule = _rules.Channels[channel];
            return rule.Value(rule.IsFromStart ? holder.Gained(channel) : holder.Points(channel));
        }

        public double Change(TechState state, int channel, double points)
        {
            TechState holder = state ?? throw new ArgumentNullException(nameof(state));
            TechChannel rule = _rules.Channels[channel];
            double before = rule.IsFromStart ? holder.Gained(channel) : holder.Points(channel);
            return rule.Value(before + points) - rule.Value(before);
        }

        private double Tradition(TechState state, TechNode node, int direction)
        {
            if (!_variants.IsActive)
            {
                return 1.0;
            }

            int axis = node.Design.Directions[direction].MainAxis();
            int same = _tree
                .InBranch(node.Branch)
                .Count(item =>
                    _tree.Nodes[item].Lane == node.Lane
                    && state.Knows(item)
                    && _tree.Nodes[item].Design.Directions[state.DesignOf(item)].MainAxis() == axis
                );
            return _variants.TraditionFactor(same);
        }
    }
}
