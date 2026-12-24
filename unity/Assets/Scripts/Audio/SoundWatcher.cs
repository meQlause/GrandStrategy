using System;
using GS.Unity.Map;
using GS.Unity.Sim;
using UnityEngine;

namespace GS.Unity.Audio
{
    internal sealed class SoundWatcher : MonoBehaviour
    {
        private const float Interval = 0.5f;

        private GameSession _session;
        private GameCues _cues;
        private GameMood _mood;
        private MapAmbience _ambience;
        private Func<bool> _isEconomyOpen;
        private float _nextAt;

        public void Watch(GameSession session, (WorldMap25D Map, MapCamera25D Camera) view, Func<bool> isEconomyOpen)
        {
            SoundBoard board = SoundBoard.Current;
            if (board == null)
            {
                return;
            }

            _session = session;
            _isEconomyOpen = isEconomyOpen;
            _cues = new GameCues(session, board);
            _mood = new GameMood(session, board.Rules, _cues.LastHeard);
            _ambience = new MapAmbience(view.Map, view.Camera, board.Rules);
            _session.StateChanged += _cues.Read;
        }

        private void Update()
        {
            if (_cues == null || Time.unscaledTime < _nextAt || _session.Sim == null)
            {
                return;
            }

            _nextAt = Time.unscaledTime + Interval;
            string mood = _mood.Read(_isEconomyOpen());
            SoundBoard.Current.Mood(mood, mood.StartsWith("suasana:perang", StringComparison.Ordinal));
            bool isAtWar = _session.Sim.ReadWarNow(_session.PlayerCountryId).AtWar;
            SoundBoard.Current.Surround(_ambience.Read(isAtWar));
        }

        private void OnDestroy()
        {
            if (_cues == null || SoundBoard.Current == null)
            {
                return;
            }

            _session.StateChanged -= _cues.Read;
            SoundBoard.Current.Surround(string.Empty);
            SoundBoard.Current.Mood(SoundBoard.MenuMood, true);
        }
    }
}
