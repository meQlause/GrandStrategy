using System;
using System.Collections.Generic;

namespace GS.Research
{
    public sealed class TechEngine
    {
        private const double MonthsPerYear = 12.0;

        private readonly TechRules _rules;
        private readonly TechPicker _picker;
        private readonly TechPlanner _planner;
        private readonly TechLines _lines;
        private readonly TechLuck _luck;

        public TechEngine(TechTree tree, TechContent content, ResearchCatalog catalog)
        {
            Tree = tree;
            _rules = (content ?? throw new ArgumentNullException(nameof(content))).Rules;
            ResearchCatalog owner = catalog ?? throw new ArgumentNullException(nameof(catalog));
            Gains = new TechGains(tree, _rules, owner.Tuning.Variants);
            _picker = new TechPicker(tree, _rules.Pace);
            _planner = new TechPlanner(tree, _rules, _picker);
            _lines = new TechLines(owner, _rules);
            _luck = new TechLuck(_rules.Pace);
        }

        public TechTree Tree { get; }

        public TechGains Gains { get; }

        public TechFocusRules Focus => _rules.Focus;

        public TechStep Step(ResearchState holder, double knowledge, TechWorld world, double year)
        {
            ResearchState owner = holder ?? throw new ArgumentNullException(nameof(holder));
            TechWorld known = world ?? throw new ArgumentNullException(nameof(world));
            TechState state = owner.Tech!;
            var step = new TechStep();
            state.AddTotal(knowledge);
            double pool = Speed(knowledge * MonthsPerYear) / MonthsPerYear * Tree.Branches.Count;
            if (IsStale(state, known, year))
            {
                _planner.Refresh(owner, known, year);
            }

            double weights = 0.0;
            for (int branch = 0; branch < Tree.Branches.Count; branch++)
            {
                weights += state.Target(branch) >= 0 ? state.Share(branch) : 0.0;
            }

            state.Speed = weights > 0.0 ? pool * MonthsPerYear / weights : 0.0;
            for (int branch = 0; branch < Tree.Branches.Count; branch++)
            {
                if (state.Target(branch) >= 0)
                {
                    state.SetBank(branch, state.Bank(branch) + (pool * state.Share(branch) / weights));
                    Settle(owner, branch, (known, year), step);
                }
            }

            return step;
        }

        public double Speed(double yearly) =>
            yearly > 0.0 ? Math.Pow(yearly / _rules.Pace.Reference, _rules.Pace.Exponent) : 0.0;

        public double Price(ResearchState holder, int index, TechWorld world, double year)
        {
            ResearchState owner = holder ?? throw new ArgumentNullException(nameof(holder));
            TechWorld known = world ?? throw new ArgumentNullException(nameof(world));
            TechPace pace = _rules.Pace;
            TechNode node = Tree.Nodes[index];
            double early = Math.Exp(Math.Max(0.0, node.Year - year) / pace.Horizon);
            double spread = 1.0 - (pace.SpreadDiscount * Math.Sqrt(known.Share(index)));
            return node.Cost * early * spread * _luck.Draw(owner, node);
        }

        public void Steal(ResearchState thief, ResearchState target, double fraction)
        {
            TechState taker = (thief ?? throw new ArgumentNullException(nameof(thief))).Tech!;
            TechState source = (target ?? throw new ArgumentNullException(nameof(target))).Tech!;
            for (int branch = 0; branch < Tree.Branches.Count; branch++)
            {
                double secrets = 0.0;
                foreach (int index in Tree.InBranch(branch))
                {
                    secrets += source.Knows(index) && !taker.Knows(index) ? Tree.Nodes[index].Cost : 0.0;
                }

                double bank = taker.Bank(branch) + (secrets * fraction);
                taker.SetBank(branch, Math.Max(taker.Bank(branch), Math.Min(bank, _rules.Pace.MaxBank)));
            }
        }

        public bool IsOpen(TechState state, int index, TechWorld world) =>
            _picker.IsOpen(state ?? throw new ArgumentNullException(nameof(state)), index, world);

        public bool SetGoal(TechState state, int index)
        {
            TechState holder = state ?? throw new ArgumentNullException(nameof(state));
            if (index >= 0 && holder.Knows(index))
            {
                return false;
            }

            holder.Goal = index;
            holder.PlanYear = -1;
            return true;
        }

        public bool SetFocus(TechState state, string branchId, int level)
        {
            int branch = Tree.BranchIndex(branchId);
            if (branch < 0 || level < 0 || level >= _rules.Focus.Weights.Count)
            {
                return false;
            }

            (state ?? throw new ArgumentNullException(nameof(state))).SetFocus(branch, (TechFocus)level);
            return true;
        }

        public bool Plan(TechState state, string techId, int direction)
        {
            TechState holder = state ?? throw new ArgumentNullException(nameof(state));
            int index = Tree.IndexOf(techId);
            bool isFree = index >= 0 && !holder.Knows(index);
            if (!isFree || direction < 0 || direction >= Tree.Nodes[index].Design.Directions.Count)
            {
                return false;
            }

            holder.Plan(index, direction);
            return true;
        }

        public IReadOnlyCollection<int> Chain(TechState state) =>
            state != null && state.Goal >= 0 ? _picker.Chain(state, state.Goal) : new HashSet<int>();

        public void Learn(ResearchState holder, int index, int direction)
        {
            ResearchState owner = holder ?? throw new ArgumentNullException(nameof(holder));
            Gains.Learn(owner.Tech!, index, direction);
            _lines.Raise(owner, Tree.Nodes[index], direction);
            if (owner.Tech!.Goal == index)
            {
                SetGoal(owner.Tech, -1);
            }
        }

        private bool IsStale(TechState state, TechWorld world, double year)
        {
            bool isStale = state.PlanYear != (int)year;
            for (int branch = 0; branch < Tree.Branches.Count && !isStale; branch++)
            {
                int target = state.Target(branch);
                isStale = target >= 0 && !_picker.IsOpen(state, target, world);
            }

            return isStale;
        }

        private void Settle(ResearchState holder, int branch, (TechWorld World, double Year) now, TechStep step)
        {
            TechState state = holder.Tech!;
            int target = state.Target(branch);
            double price = Price(holder, target, now.World, now.Year);
            if (state.Bank(branch) < price)
            {
                return;
            }

            state.SetBank(branch, Math.Min(state.Bank(branch) - price, _rules.Pace.MaxBank));
            bool isFirst = now.World.Holders(target) == 0;
            Learn(holder, target, TechDesigner.Pick(holder, Tree.Nodes[target]));
            now.World.Learn(target);
            state.SetTarget(branch, -1);
            step.Found++;
            step.IsBreakthrough |= isFirst || _luck.IsLeap(holder, Tree.Nodes[target]);
        }
    }
}
