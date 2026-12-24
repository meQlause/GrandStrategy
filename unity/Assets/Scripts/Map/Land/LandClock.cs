using System.Collections.Generic;
using GS.Core;
using GS.Land;
using GS.Sim;
using GS.Unity.Sim;

namespace GS.Unity.Map
{
    internal sealed class LandClock
    {
        private readonly GameSession _session;
        private readonly Dictionary<string, ProvinceLandReading> _lands = new Dictionary<string, ProvinceLandReading>();
        private long _year = -1;
        private int _campaign;

        public LandClock(GameSession session)
        {
            _session = session;
            _session.WeekPassed += OnWeek;
            _session.StateChanged += OnJump;
            OnJump();
        }

        public float Part => (float)(_session.Date % TickScheduler.WeeksPerYear) / TickScheduler.WeeksPerYear;

        public float SeaLevel { get; private set; }

        public bool TryLand(string id, out ProvinceLandReading land) => _lands.TryGetValue(id, out land);

        public void Close()
        {
            _session.WeekPassed -= OnWeek;
            _session.StateChanged -= OnJump;
        }

        public bool TryNeed(string provinceId, out LandNeed need)
        {
            if (!_lands.TryGetValue(provinceId, out ProvinceLandReading land))
            {
                need = default;
                return false;
            }

            var before = new LandNeed(land.LastDevelopment, land.LastFootprint, land.LastRuin);
            need = before.Toward(new LandNeed(land.Development, land.Footprint, land.Ruin), Part);
            return true;
        }

        private void OnWeek()
        {
            if (_session.Week / TickScheduler.WeeksPerYear != _year)
            {
                Adopt();
            }
        }

        private void OnJump()
        {
            if (_campaign != _session.Campaign)
            {
                Adopt();
            }
        }

        private void Adopt()
        {
            if (_session.Sim == null)
            {
                return;
            }

            _campaign = _session.Campaign;
            _year = _session.Week / TickScheduler.WeeksPerYear;
            SeaLevel = (float)_session.Sim.Climate.SeaLevelMeters;
            foreach (ProvinceLandReading land in _session.Sim.ReadProvinceLands())
            {
                _lands[land.ProvinceId] = land;
            }
        }
    }
}
