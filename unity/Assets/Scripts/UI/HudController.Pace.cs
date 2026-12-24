using GS.Unity.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    public sealed partial class HudController
    {
        private RefreshPace _windowPace;
        private RefreshPace _mapPace;

        private void WatchClock()
        {
            ClockConfig config = _session.Config;
            _windowPace = new RefreshPace(config.windowSeconds, RefreshWindows);
            _mapPace = new RefreshPace(config.mapSeconds, _chrome.Refresh);
            _session.StateChanged += AskRefresh;
            _session.PaceChanged += OnPaceChanged;
            _session.Forecasts.Arrived += _windowPace.Ask;
        }

        private void Update()
        {
            if (_mapPace == null)
            {
                return;
            }

            _session.Frame(Time.unscaledDeltaTime);
            _windowPace.Tick();
            _mapPace.Tick();
        }

        private void OnDestroy() => _session?.Close();

        private void Toggle()
        {
            UiSound.Cue("waktu:laju");
            _session.Toggle();
        }

        private void Shift(int steps)
        {
            UiSound.Cue("waktu:laju");
            _session.Shift(steps);
        }

        private void AskRefresh()
        {
            _bottomBar.Show(_session);
            _windowPace.Ask();
            _mapPace.Ask();
        }

        private void OnPaceChanged()
        {
            _bottomBar.Show(_session);
            if (_session.IsPaused)
            {
                _windowPace.Hurry();
                _mapPace.Hurry();
            }
        }
    }
}
