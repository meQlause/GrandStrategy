using System.Collections.Generic;

namespace GS.Research
{
    internal sealed class TechWishes
    {
        private const double GoalPull = 2000.0;
        private const double FocusPull = 1000.0;

        private readonly HashSet<int>? _goal;
        private readonly HashSet<int> _focus;

        public TechWishes(HashSet<int>? goal, HashSet<int> focus)
        {
            _goal = goal;
            _focus = focus;
        }

        public bool IsEmpty => _goal == null && _focus.Count == 0;

        public double Pull(int index)
        {
            if (_goal?.Contains(index) == true)
            {
                return GoalPull;
            }

            return _focus.Contains(index) ? FocusPull : 0.0;
        }
    }
}
