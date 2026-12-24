using System;
using System.Collections.Generic;
using System.Linq;

namespace GS.Core
{
    public sealed class ProgramRules
    {
        public ProgramRules(IReadOnlyList<ProgramPackage> packages)
        {
            Packages = packages ?? throw new ArgumentNullException(nameof(packages));
            var effects = packages.SelectMany(item => item.Levels).SelectMany(level => level);
            var named = new HashSet<string>(effects.Select(item => item.Target));
            Priced = named
                .Select(StockOf)
                .Where(id => id.Length > 0)
                .Distinct()
                .Select(id => new PricedStock(id))
                .ToList();
            WorkerKeys = named
                .Where(item => item.StartsWith(ProgramKeys.Workers, StringComparison.Ordinal))
                .ToDictionary(item => item.Substring(ProgramKeys.Workers.Length), item => item);
        }

        public static ProgramRules None { get; } = new ProgramRules(new List<ProgramPackage>());

        public IReadOnlyList<ProgramPackage> Packages { get; }

        public IReadOnlyList<PricedStock> Priced { get; }

        public IReadOnlyDictionary<string, string> WorkerKeys { get; private set; }

        public HabitRules Habit { get; private set; } = HabitRules.None;

        public DemandRules Demand { get; private set; } = DemandRules.None;

        public ProjectRules Project { get; private set; } = ProjectRules.None;

        public WageRules Wages { get; private set; } = WageRules.None;

        public bool IsActive => Packages.Count > 0;

        public ProgramRules WithWages(WageRules wages) =>
            new ProgramRules(Packages)
            {
                WorkerKeys = WorkerKeys,
                Habit = Habit,
                Demand = Demand,
                Project = Project,
                Wages = wages,
            };

        public ProgramRules With(HabitRules habit, DemandRules demand, ProjectRules project)
        {
            DemandRules pushed = demand ?? throw new ArgumentNullException(nameof(demand));
            var workers = WorkerKeys.ToDictionary(item => item.Key, item => item.Value);
            foreach (string target in pushed.Targets)
            {
                workers[target] = ProgramKeys.Workers + target;
            }

            return new ProgramRules(Packages)
            {
                WorkerKeys = workers,
                Habit = habit,
                Demand = pushed,
                Project = project,
                Wages = Wages,
            };
        }

        private static string StockOf(string target)
        {
            if (target.StartsWith(ProgramKeys.Subsidy, StringComparison.Ordinal))
            {
                return target.Substring(ProgramKeys.Subsidy.Length);
            }

            bool isCap = target.StartsWith(ProgramKeys.Cap, StringComparison.Ordinal);
            return isCap ? target.Substring(ProgramKeys.Cap.Length) : string.Empty;
        }
    }
}
