using UnityEngine.EventSystems;

namespace GS.Unity.UI
{
    public sealed partial class HudController
    {
        private HudRaycaster _raycaster;

        private void WatchTurns()
        {
            _session.BusyChanged += HoldInput;
            _session.WeekPassed += ShowWeek;
        }

        private void Advance(int weeks)
        {
            if (_session.IsBusy)
            {
                return;
            }

            UiSound.Cue("HudTopBarEvents.Advance");
            StartCoroutine(_session.AdvanceInBackground(weeks));
        }

        private void HoldInput()
        {
            _raycaster.IsHeld = _session.IsBusy;
            if (EventSystem.current != null)
            {
                EventSystem.current.sendNavigationEvents = !_session.IsBusy;
            }

            ShowWeek();
        }

        private void ShowWeek() => _bottomBar.Show(_session);
    }
}
