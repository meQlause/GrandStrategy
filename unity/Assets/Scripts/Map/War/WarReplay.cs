using System;
using System.Collections.Generic;
using GS.Sim;
using GS.Unity.Sim;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class WarReplay
    {
        private readonly GameSession _session;
        private readonly WarReplayConfig _config;
        private readonly List<WarFrame> _frames = new List<WarFrame>();
        private int _campaign;
        private List<WarMoment> _upcoming;
        private float _shown;
        private float _rate;
        private float _hold;

        public WarReplay(GameSession session, WarReplayConfig config)
        {
            _session = session;
            _config = config;
            Restart();
        }

        public event Action<WarMoment> Reached;
        public event Action Restarted;

        public WarFrame Current => _frames[0];
        public WarFrame Next => _frames.Count > 1 ? _frames[1] : _frames[0];
        public float Fraction => _shown;
        public bool IsMoving => _frames.Count > 1 || _hold > 0f;
        public bool IsShort { get; private set; }

        public IReadOnlyList<WarMoment> Upcoming => _upcoming ??= WarMomentFinder.Between(Current, Next);

        public void Record()
        {
            if (_campaign != _session.Campaign || _session.Week <= _frames[^1].Week)
            {
                Restart();
                return;
            }

            _upcoming = _frames.Count == 1 ? null : _upcoming;
            foreach (WeekView week in _session.Step.Weeks)
            {
                _frames.Add(new WarFrame(week.Week, week.Fronts, week.MovedGround));
            }
        }

        public void Commit()
        {
            if (_campaign != _session.Campaign)
            {
                Restart();
                return;
            }

            float weeks = _frames.Count - 1 - _shown;
            float speed = _session.Speed.weeks;
            IsShort = weeks > _config.shortFrom;
            float level = weeks * speed / Mathf.Max(1, _session.Step.Weeks.Count);
            _rate = Mathf.Max(Mathf.Min(level, speed * _config.catchUp), weeks / _config.longestLag);
        }

        public void Advance(float delta)
        {
            float left = delta;
            if (_hold > 0f)
            {
                float used = Mathf.Min(_hold, left);
                _hold -= used;
                left -= used;
            }

            _shown += _frames.Count > 1 ? left * _rate : 0f;
            while (_shown >= 1f && _frames.Count > 1)
            {
                Step();
            }

            _shown = _frames.Count > 1 ? _shown : 0f;
        }

        private void Step()
        {
            IReadOnlyList<WarMoment> moments = Upcoming;
            _frames.RemoveAt(0);
            _upcoming = null;
            _shown -= 1f;
            foreach (WarMoment moment in moments)
            {
                Reached?.Invoke(moment);
                Pause(moment);
            }
        }

        private void Pause(WarMoment moment)
        {
            if (!IsShort && moment.Involves(_session.PlayerCountryId))
            {
                _hold = Mathf.Max(_hold, _config.hold / Mathf.Max(1f, _session.Speed.weeks));
                _shown = 0f;
            }
        }

        private void Restart()
        {
            _campaign = _session.Campaign;
            _frames.Clear();
            _frames.Add(Read());
            _shown = 0f;
            _hold = 0f;
            _upcoming = null;
            Restarted?.Invoke();
        }

        private WarFrame Read() =>
            new WarFrame(_session.Sim.CurrentWeek, _session.Sim.ReadFronts(), _session.Sim.ReadMovedGround());
    }
}
