using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GS.Sim;
using Steps = System.Collections.Generic.Dictionary<string, int>;

namespace GS.Unity.Sim
{
    public sealed class PolicyForecasts
    {
        private readonly GameSession _session;
        private readonly Dictionary<string, (PolicyProjection Result, int Stamp)> _known =
            new Dictionary<string, (PolicyProjection Result, int Stamp)>();
        private readonly Dictionary<string, Steps> _wanted = new Dictionary<string, Steps>();
        private Task<Dictionary<string, PolicyProjection>> _work;
        private int _workStamp;
        private int _campaign;

        public PolicyForecasts(GameSession session)
        {
            _session = session;
        }

        public event Action Arrived;

        public bool TryRead(IReadOnlyDictionary<string, int> changes, out PolicyProjection result)
        {
            if (_campaign != _session.Campaign)
            {
                _known.Clear();
                _campaign = _session.Campaign;
            }

            var ordered = changes.OrderBy(item => item.Key, StringComparer.Ordinal);
            string key = string.Join("|", ordered.Select(item => item.Key + ":" + item.Value));
            bool isKnown = _known.TryGetValue(key, out (PolicyProjection Result, int Stamp) entry);
            if (!isKnown || entry.Stamp != _session.Stamp)
            {
                _wanted[key] = changes.ToDictionary(item => item.Key, item => item.Value);
            }

            result = entry.Result;
            return isKnown;
        }

        public void Tick()
        {
            if (_work != null && _work.IsCompleted)
            {
                Adopt();
            }

            if (_work == null && _wanted.Count > 0)
            {
                Start();
            }
        }

        private void Start()
        {
            List<KeyValuePair<string, Steps>> batch = _wanted.ToList();
            _wanted.Clear();
            _workStamp = _session.Stamp;
            Func<Simulation> copy = _session.Copier();
            _work = Task.Run(() => Compute(copy(), batch));
        }

        private void Adopt()
        {
            Task<Dictionary<string, PolicyProjection>> done = _work;
            _work = null;
            foreach (KeyValuePair<string, PolicyProjection> item in done.GetAwaiter().GetResult())
            {
                _known[item.Key] = (item.Value, _workStamp);
            }

            Arrived?.Invoke();
        }

        private static Dictionary<string, PolicyProjection> Compute(
            Simulation world,
            List<KeyValuePair<string, Steps>> batch
        ) => batch.ToDictionary(item => item.Key, item => world.Player.Hud.ProjectInForce(item.Value));
    }
}
