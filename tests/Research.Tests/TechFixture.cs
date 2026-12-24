using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Research;

namespace GS.Tests.Research
{
    internal static class TechFixture
    {
        public const string Works = "works";
        public const string Arms = "arms";

        private static readonly TechLane[] Lanes = { new TechLane("main", "Main") };

        public static ResearchCatalog Catalog { get; } =
            new ResearchCatalog(TestCatalog.Tuning, new[] { TestCatalog.Warhead }, TestCatalog.Links);

        public static TechContent Content(double risk = 0.0)
        {
            var branches = new[] { new TechBranch(Works, "Works", Lanes), new TechBranch(Arms, "Arms", Lanes) };
            var technologies = new[]
            {
                Tech("mill", Works, 2000.0),
                Tech("steam", Works, 2010.0, "mill"),
                Tech("atom", Works, 2020.0, "steam"),
                Tech("sword", Arms, 2000.0),
                Tech("cannon", Arms, 2012.0, "sword", "steam"),
            };
            return new TechContent(Rules(risk), branches, technologies, new[] { Family() })
            {
                StartGroups = new Dictionary<string, ISet<string>> { ["old"] = new HashSet<string> { "aaa" } },
            };
        }

        public static TechEngine Engine(TechContent content, long seed = 5) =>
            new TechEngine(TechTreeBuilder.Build(content, seed), content, Catalog);

        public static ResearchState Holder(TechEngine engine, string countryId)
        {
            ResearchState state = ResearchState.ForCountry(3, countryId);
            state.Tech = new TechState(engine.Tree, engine.Gains.Channels.Count);
            return state;
        }

        public static TechWorld World(TechEngine engine, params ResearchState[] holders)
        {
            var world = new TechWorld(engine.Tree);
            world.Count(holders.Select(item => item.Tech!).ToList());
            return world;
        }

        public static void Run(TechEngine engine, ResearchState holder, int months)
        {
            TechWorld world = World(engine, holder);
            for (int month = 0; month < months; month++)
            {
                engine.Step(holder, 10.0, world, TickScheduler.StartYear + (month / 12.0));
            }
        }

        private static TechDefinition Tech(string id, string branch, double year, params string[] needs) =>
            new TechDefinition(id, id, new TechPlace(branch, "main"), year)
            {
                Design = Design(),
                Needs = needs.Select(need => (IReadOnlyList<string>)new[] { need }).ToList(),
                Start = id == "mill" ? new TechStart(5000.0, "old") : null,
            };

        private static TechDesign Design()
        {
            var fast = new TechDirection("fast", "Fast", new[] { 1.5, 0.5, 1.0 })
            {
                Drawback = new TechEffect("smoke", -2.0, 0),
            };
            var safe = new TechDirection("safe", "Safe", new[] { 0.5, 1.5, 1.0 });
            var effects = new[] { new TechEffect("output", 4.0, 0), new TechEffect("smoke", 1.0, 1) };
            return new TechDesign(new[] { "speed", "care", "cost" }, new[] { fast, safe }, effects);
        }

        private static TechFamily Family()
        {
            var steps = Enumerable.Range(0, 6);
            var names = steps.Select(item => new TechName("far_" + item, "Far " + item, true)).ToList();
            return new TechFamily("family_far", new TechPlace(Works, "main"), names, Design())
            {
                Needs = new[] { new[] { "atom" } },
            };
        }

        private static TechRules Rules(double risk)
        {
            var pace = new TechPace(120.0, 0.5, 12.0) { MaxBank = 3.0, MinCost = 1.0, MaxCost = 20.0 };
            var future = new TechFuture(1.0, 2100.0, 2495.0)
            {
                StartSpan = 100.0,
                ShortStep = 20.0,
                LongStep = 60.0,
                RiskyChance = risk,
                DriftFrom = 2500.0,
            };
            var focus = new TechFocusRules(
                new[] { 0.5, 1.0, 2.0 },
                new Dictionary<string, IReadOnlyDictionary<string, double>>()
            );
            var curve = new TechCurve(0.01, 0.5, 0.3);
            var channels = new[]
            {
                new TechChannel("output", "Output", new[] { "mill" }, curve),
                new TechChannel("smoke", "Smoke", new[] { "smoke" }, curve),
            };
            return new TechRules(pace, future, focus, channels)
            {
                Lines = new Dictionary<string, IReadOnlyList<TechLineStep>>
                {
                    ["cannon"] = new[] { new TechLineStep("warhead", 1, new[] { "balanced", "heavy" }) },
                },
            };
        }
    }
}
