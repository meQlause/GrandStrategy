using System;
using System.Collections.Generic;
using System.Linq;
using GS.Research;

namespace GS.Sim
{
    public sealed class TechBoard
    {
        private const double SightYears = 45.0;
        private const int SightSteps = 8;

        private readonly TechDesk _desk;
        private readonly ResearchStep _step;

        internal TechBoard(TechDesk desk, ResearchStep step)
        {
            _desk = desk;
            _step = step;
        }

        public TechTree Tree => _desk.Engine.Tree;

        public IReadOnlyList<TechChannel> Channels => _desk.Engine.Gains.Channels;

        public double Year => _desk.Year;

        public TechState State(string countryId) => _step.State(countryId).Tech!;

        public int IndexOf(string techId) => Tree.IndexOf(techId);

        public bool Knows(string countryId, string techId)
        {
            int index = Tree.IndexOf(techId);
            return index >= 0 && State(countryId).Knows(index) && !Tree.Nodes[index].Definition.IsDeadEnd;
        }

        public TechStatus Status(string countryId, int index)
        {
            TechState state = State(countryId);
            TechNode node = Tree.Nodes[index];
            if (node.Definition.IsDeadEnd && _desk.World.Holders(index) > 0)
            {
                return TechStatus.DeadEnd;
            }

            if (state.Knows(index))
            {
                return TechStatus.Known;
            }

            if (state.Target(node.Branch) == index)
            {
                return TechStatus.Active;
            }

            if (_desk.Engine.IsOpen(state, index, _desk.World))
            {
                return TechStatus.Open;
            }

            return IsHidden(node) ? TechStatus.Fogged : TechStatus.Locked;
        }

        public double Progress(string countryId, int index)
        {
            double price = Price(countryId, index);
            double bank = State(countryId).Bank(Tree.Nodes[index].Branch);
            return price > 0.0 ? Math.Min(1.0, bank / price) : 1.0;
        }

        public double YearsLeft(string countryId, int index)
        {
            TechState state = State(countryId);
            int branch = Tree.Nodes[index].Branch;
            double pace = state.Speed * state.Share(branch);
            double missing = Price(countryId, index) - state.Bank(branch);
            return pace > 0.0 ? Math.Max(0.0, missing / pace) : double.PositiveInfinity;
        }

        public IReadOnlyCollection<int> GoalChain(string countryId) => _desk.Engine.Chain(State(countryId));

        public IReadOnlyList<TechGainReading> Gains(string countryId, int index, int direction)
        {
            TechGains gains = _desk.Engine.Gains;
            TechState state = State(countryId);
            double sign = state.Knows(index) ? -1.0 : 1.0;
            return gains
                .PointsOf(Tree.Nodes[index], direction)
                .GroupBy(item => item.Channel, item => item.Points)
                .Select(group => (Channel: group.Key, Points: group.Sum()))
                .OrderByDescending(item => item.Points)
                .Select(item => new TechGainReading(
                    gains.Channels[item.Channel].Name,
                    sign * gains.Change(state, item.Channel, sign * item.Points),
                    item.Points >= 0.0
                ))
                .ToList();
        }

        private bool IsHidden(TechNode node) =>
            node.Year > Year + SightYears
            && Tree.InBranch(node.Branch).Count(item => IsBetween(item, node.Index)) >= SightSteps;

        private bool IsBetween(int item, int last) => item < last && Tree.Nodes[item].Year > Year;

        private double Price(string countryId, int index) =>
            _desk.Engine.Price(_step.State(countryId), index, _desk.World, Year);
    }
}
