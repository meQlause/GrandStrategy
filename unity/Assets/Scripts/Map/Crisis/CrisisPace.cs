using GS.Unity.Sim;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CrisisPace
    {
        private readonly GameSession _session;
        private readonly CrisisPaceConfig _config;
        private float _rest;
        private float _rate;

        public CrisisPace(GameSession session, CrisisPaceConfig config)
        {
            _session = session;
            _config = config;
            _rate = config.idle;
            Week = session.Week;
        }

        public float Week { get; private set; }

        public void Tick() => _rest = _config.restSeconds;

        public float Step(float delta)
        {
            _rest -= delta;
            bool isRunning = _session.IsBusy || _rest > 0f;
            _rate = Mathf.MoveTowards(_rate, isRunning ? 1f : _config.idle, delta);
            float gap = _session.Week - Week;
            Week = Mathf.Abs(gap) > 0.01f ? Week + gap * WarView.Damp(2f, delta) : _session.Week;
            return _rate;
        }
    }
}
