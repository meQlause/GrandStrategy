using GS.Sim;
using GS.Unity.Audio;
using GS.Unity.Map;
using GS.Unity.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    public sealed partial class HudController : MonoBehaviour
    {
        private const int EconomyScreen = 1;

        private GameSession _session;
        private WorldMap25D _map;
        private MapCamera25D _camera;
        private LiveMapMarkers _markers;
        private LivingWorld3D _livingWorld;
        private System.Action _onReturnToMenu;
        private EraThemeAndAudio _theme;
        private HudReadings _readings;
        private HudTopBar _topBar;
        private HudBottomBar _bottomBar;
        private HudScreens _screens;
        private HudDrawer _drawer;
        private HudTooltipPanel _tooltip;
        private HudChrome _chrome;
        private HudSheets _sheets;
        private QuickSummary _summary;
        private readonly HudPanels _panels = new HudPanels();

        public void Initialize(
            GameSession session,
            WorldMap25D map,
            MapCamera25D camera,
            LiveMapMarkers markers,
            LivingWorld3D livingWorld,
            System.Action onReturnToMenu
        )
        {
            _session = session;
            _map = map;
            _camera = camera;
            _markers = markers;
            _livingWorld = livingWorld;
            _onReturnToMenu = onReturnToMenu;
            _theme = gameObject.AddComponent<EraThemeAndAudio>();
            BuildCanvas();
            gameObject
                .AddComponent<SoundWatcher>()
                .Watch(_session, (_map, _camera), () => _screens.IsOpen && _screens.Active == EconomyScreen);
            _session.StateChanged += Refresh;
            WatchTurns();
            Refresh();
        }

        public void ShowCountryCard(WorldCountryEntry entry)
        {
            if (_session.IsBusy)
            {
                return;
            }

            UiSound.Cue("peta:pilih");
            _session.SelectedCountryId = entry.id;
            _map.SetSelected(entry.id);
            if (entry.id == _session.PlayerCountryId)
            {
                OpenScreen(_screens.Active < 0 ? 0 : _screens.Active);
                return;
            }

            PrepareSheet();
            _sheets.OpenCountry();
        }

        public void ShowExplainTooltip(string countryId, string topic)
        {
            if (_session.IsBusy)
            {
                return;
            }

            CloseOverlays();
            _tooltip.ShowTopic(countryId, topic);
        }

        private void OpenCompare()
        {
            PrepareSheet();
            _sheets.OpenCompare();
        }

        private void OpenAllLevers()
        {
            PrepareSheet();
            _sheets.OpenLevers();
        }

        private void PrepareSheet()
        {
            CloseOverlays();
            if (!UiMetrics.IsWide)
            {
                _screens.Close();
                _panels.HideAll();
            }
        }

        private void OpenLevers(int screen, int tab)
        {
            OpenScreen(screen);
            _screens.PickTab(tab);
        }

        private void OpenKenapa(HudIndicatorDef def)
        {
            PrepareSheet();
            _sheets.HideAll();
            _topBar.Select(def.id);
            _sheets.Kenapa.Show(def);
        }

        private void OpenChronicle()
        {
            CloseOverlays();
            _panels.Chronicle.Open();
        }

        private void OnPolicyApplied()
        {
            _theme?.PlaySeal();
            Refresh();
        }

        private void CloseEverything()
        {
            CloseOverlays();
            PrepareSheet();
            if (!UiMetrics.IsWide)
            {
                _sheets.HideAll();
                _panels.HideAll();
            }
        }

        private void CloseOverlays()
        {
            _drawer?.Hide();
            _tooltip?.Hide();
            _summary?.Hide();
        }

        private void ToggleScreen(int index)
        {
            if (_screens.IsOpen && _screens.Active == index)
            {
                _screens.CloseFront();
                return;
            }

            OpenScreen(index);
        }

        private void OpenScreen(int index)
        {
            if (!UiMetrics.IsWide)
            {
                _sheets.HideAll();
                _panels.HideAll();
            }

            _screens.Open(index);
        }

        private void Refresh()
        {
            CountrySnapshot player = _session.ReadCountry(_session.PlayerCountryId);
            string name =
                _map.Table != null && _map.Table.TryById(_session.PlayerCountryId, out WorldCountryEntry entry)
                    ? entry.name
                    : _session.PlayerCountryId.ToUpperInvariant();
            string subtitle = "Anda";
            if (player != null)
            {
                subtitle = $"Peringkat {player.Ranking.Rank} dunia";
            }

            _topBar.Refresh(name, subtitle);
            _bottomBar.Show(_session);
            Fade.IsEnabled = !_theme.LowGraphicsMode;
            _sheets?.Refresh();

            _screens.RefreshBody();

            _chrome.Refresh();
        }
    }
}
