using System;
using GS.Core;

namespace GS.Sim
{
    public sealed partial class Simulation
    {
        public Simulation Fork() => new ForkMap().Fork(this);

        protected override void Rewire(ForkMap map)
        {
            ForkMap forks = map ?? throw new ArgumentNullException(nameof(map));
            _models = forks.Fork(_models);
            _actors = forks.Fork(_actors);
            _market = forks.Fork(_market);
            _runs = forks.Copy(_runs, list => list.ConvertAll(item => forks.Fork(item)));
            _flows = forks.Fork(_flows);
            _history = forks.Fork(_history);
            _events = forks.Fork(_events);
            _weather = forks.Fork(_weather);
            _rankings = forks.Fork(_rankings);
            _secession = forks.Fork(_secession);
            _collapse = forks.Fork(_collapse);
            _player = forks.Fork(_player);
            _charts = forks.Fork(_charts);
            _week = forks.Fork(_week);
            YearCompleted = null;
            _secession.Connect(RegisterCountry, _actors.ResetForRevival);
            WatchCollapses();
            HoldPlayerEvents();
        }
    }
}
