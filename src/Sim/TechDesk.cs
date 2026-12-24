using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Research;
using Incomes = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Sim
{
    internal sealed class TechDesk
    {
        private readonly TechStarter _starter;
        private readonly Incomes _incomes;
        private readonly TechWorld _world;
        private readonly string[] _sources;
        private int _month;

        public TechDesk(ResearchCatalog catalog, TechContent content, long seed, Incomes incomes)
        {
            Engine = new TechEngine(TechTreeBuilder.Build(content, seed), content, catalog);
            _starter = new TechStarter(Engine, content);
            _incomes = incomes;
            _world = new TechWorld(Engine.Tree);
            _sources = content.Rules.Channels.Select(item => TechTargets.Source + item.ChannelId).ToArray();
        }

        private TechDesk(TechDesk source)
        {
            Engine = source.Engine;
            _starter = source._starter;
            _incomes = source._incomes;
            _world = source._world.Watch();
            _sources = source._sources;
            _month = source._month;
        }

        public TechEngine Engine { get; }

        public TechWorld World => _world;

        public double Year => TickScheduler.StartYear + (_month / (double)TickScheduler.MonthsPerYear);

        public string? PlayerId { get; set; }

        public TechDesk Fork() => new TechDesk(this);

        public void Begin(ResearchState state, string countryId)
        {
            state.Tech = NewState();
            _starter.Begin(state, countryId, _incomes.GetValueOrDefault(countryId));
        }

        public void Inherit(ResearchState child, ResearchState parent, double fraction)
        {
            child.Tech = NewState();
            _starter.Inherit(child, parent, fraction);
        }

        public void OpenMonth(IReadOnlyList<TechState> living)
        {
            _world.Count(living);
            _month++;
        }

        public TechStep Step(Country country, ResearchState state, double knowledge)
        {
            Apply(country, state.Tech!);
            TechStep step = Engine.Step(state, knowledge, _world, Year);
            Apply(country, state.Tech!);
            return step;
        }

        private void Apply(Country country, TechState state)
        {
            if (!state.IsDirty)
            {
                return;
            }

            state.IsDirty = false;
            IReadOnlyList<TechChannel> channels = Engine.Gains.Channels;
            for (int index = 0; index < channels.Count; index++)
            {
                double value = Engine.Gains.Value(state, index);
                double factor = channels[index].IsAddend ? 1.0 : 1.0 + value;
                double addend = channels[index].IsAddend ? value : 0.0;
                string gated = channels[index].GatedRecipe;
                if (gated.Length > 0)
                {
                    country.Modifiers.Put(TechTargets.GateSource, gated, state.Points(index) > 0.0 ? 1.0 : 0.0, 0.0);
                }

                foreach (string target in channels[index].Targets)
                {
                    country.Modifiers.Put(_sources[index], target, factor, addend);
                }
            }
        }

        private TechState NewState() => new TechState(Engine.Tree, Engine.Gains.Channels.Count);
    }
}
