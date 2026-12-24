using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;

namespace GS.Sim
{
    internal sealed class WorldRunner
    {
        private readonly StepCosts _costs;
        private readonly ClockRules _rules;

        public WorldRunner(StepCosts costs, ClockRules rules)
        {
            _costs = costs;
            _rules = rules;
        }

        public WorldStep? Finish(StepJob job, Simulation world)
        {
            YearSnapshotEventArgs? year = null;
            EventHandler<YearSnapshotEventArgs> keep = (_, args) => year = args;
            world.YearCompleted += keep;
            world.StopWhen(job.Token);
            try
            {
                var weeks = new List<WeekView>();
                Skip(world, job.IsYear ? job.EndWeek - 1 : world.CurrentWeek);
                List<string> news = Walk(world, job.EndWeek, weeks);
                world.YearCompleted -= keep;
                world.StopWhen(CancellationToken.None);
                return new WorldStep(world)
                {
                    Weeks = weeks,
                    News = news,
                    Year = year,
                };
            }
            catch (OperationCanceledException)
            {
                return null;
            }
        }

        private List<string> Walk(Simulation world, long endWeek, List<WeekView> weeks)
        {
            HashSet<string> known = PlayerNews.Read(world, _rules.PauseOn);
            var news = new List<string>();
            while (world.CurrentWeek < endWeek && news.Count == 0)
            {
                RunWeek(world);
                weeks.Add(new WeekView(world));
                news = PlayerNews.Read(world, _rules.PauseOn).Where(item => !known.Contains(item)).ToList();
            }

            return news;
        }

        private void Skip(Simulation world, long endWeek)
        {
            while (world.CurrentWeek < endWeek)
            {
                RunWeek(world);
            }
        }

        private void RunWeek(Simulation world)
        {
            long week = world.CurrentWeek;
            var watch = Stopwatch.StartNew();
            world.RunWeeks(1);
            _costs.SeeWeek(week, watch.Elapsed.TotalSeconds);
        }
    }
}
