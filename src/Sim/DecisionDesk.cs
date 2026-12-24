using System.Collections.Generic;
using GS.Actors;
using GS.Core;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;
using Governments = System.Collections.Generic.Dictionary<string, GS.Actors.Government>;
using Sources = System.Collections.Generic.Dictionary<string, GS.Actors.IDecisionSource>;

namespace GS.Sim
{
    internal sealed class DecisionDesk : Forkable
    {
        private ModelSet _models;
        private Governments _governments;
        private Sources _sources;

        public DecisionDesk(ModelSet models, Governments governments, Sources sources)
        {
            _models = models;
            _governments = governments;
            _sources = sources;
        }

        public Verdict? Decide(Country country, IReadOnlyList<Candidate> all, ForecastPlan plan)
        {
            return Run(country, all, plan, false);
        }

        public Verdict? DecideForced(Country country, IReadOnlyList<Candidate> all, ForecastPlan plan)
        {
            return Run(country, all, plan, true);
        }

        protected override void Rewire(ForkMap map)
        {
            _models = map.Fork(_models);
            _governments = map.CopyEach(_governments, map.Fork);
            _sources = map.Copy(_sources);
        }

        private Verdict? Run(Country country, IReadOnlyList<Candidate> all, ForecastPlan plan, bool mustChoose)
        {
            string id = country.CountryId;
            Government government = _governments[id];
            IReadOnlyList<Candidate> affordable = CapitalGate.Within(all, government.Capital);
            if (affordable.Count < 2)
            {
                return null;
            }

            var forecaster = new CountryForecaster(_models, country, government.Queue, plan);
            Amounts power = _models.Society.Read(id).Power;
            var standing = new Standing(power, government.Leader, plan.Key.Year, government.CapitalFill);
            var context = new DecisionContext(affordable, standing, forecaster, government.Capital);
            return _sources[id].Decide(mustChoose ? context.WithMustChoose() : context);
        }
    }
}
