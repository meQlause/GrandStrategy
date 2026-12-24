using GS.Sim;
using GS.Unity.Map;
using GS.Unity.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    public sealed class HudController : MonoBehaviour
    {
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
        private HudScreenCard _screenCard;
        private HudDrawer _drawer;
        private HudTooltipPanel _tooltip;
        private HudAdvisorCard _advisor;
        private KenapaWindow _kenapa;
        private CompareWindow _compare;
        private QuickSummary _summary;
        private ChronicleToast _toast;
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
            _theme.Initialize();
            BuildCanvas();
            _session.StateChanged += Refresh;
            Refresh();
        }

        public void ShowCountryCard(WorldCountryEntry entry)
        {
            _session.SelectedCountryId = entry.id;
            _map.SetSelected(entry.id);
            OpenScreen(_screenCard.Active < 0 ? 0 : _screenCard.Active);
        }

        public void ShowExplainTooltip(string countryId, string topic)
        {
            CloseOverlays();
            _tooltip.ShowTopic(countryId, topic);
        }

        private void BuildCanvas()
        {
            var canvasGo = new GameObject("HudCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            Transform root = SafeRoot(canvasGo.transform);
            _readings = new HudReadings(_session);
            _summary = new QuickSummary(root);
            BuildPanels(root);
            _tooltip.Build(root);
            _panels.World = new WorldPanelsController(root, _session, _map, _camera, ShowCountryCard);
            _panels.Campaign = new CampaignPanelsController(
                root,
                _session,
                _map,
                _theme,
                _markers,
                _livingWorld,
                _onReturnToMenu
            );
            _panels.Chronicle = new ChroniclePanelController(root, _session);
        }

        private static Transform SafeRoot(Transform canvas)
        {
            var go = new GameObject("SafeRoot", typeof(RectTransform));
            go.transform.SetParent(canvas, false);
            Rect area = Screen.safeArea;
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(area.xMin / Screen.width, area.yMin / Screen.height);
            rect.anchorMax = new Vector2(area.xMax / Screen.width, area.yMax / Screen.height);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return go.transform;
        }

        private void BuildPanels(Transform root)
        {
            _topBar = new HudTopBar(_session, _map, _readings);
            _topBar.Build(root, TopBarEvents(), _theme);
            _toast = new ChronicleToast();
            _toast.Build(root, OpenChronicle);
            _advisor = new HudAdvisorCard();
            _advisor.Build(root, ShowAdvisor);
            _bottomBar = new HudBottomBar();
            _bottomBar.Build(root, ToggleScreen, OpenCompare);
            _screenCard = new HudScreenCard(_session, _map) { Closed = () => _bottomBar.SetActive(-1) };
            _screenCard.Build(root, id => ShowExplainTooltip(id, "stabilitas"), OnPolicyApplied);
            _tooltip = new HudTooltipPanel(_session);
            _drawer = new HudDrawer(_session, _panels, CloseOverlays, ShowAdvisor);
            _drawer.Build(root);
            BuildSheets(root);
        }

        private void BuildSheets(Transform root)
        {
            var own = new SectionContext(_session, _map, Refresh, true);
            _kenapa = new KenapaWindow(root, own, _readings)
            {
                Closed = () => _topBar.Select(string.Empty),
                OpenLevers = OpenLevers,
            };
            _compare = new CompareWindow(root, own);
        }

        private void OpenCompare()
        {
            _theme?.PlayClick();
            CloseOverlays();
            _screenCard.Close();
            _kenapa.Hide();
            _compare.Open();
        }

        private void OpenLevers(int screen, int tab)
        {
            OpenScreen(screen);
            _screenCard.PickTab(tab);
        }

        private HudTopBarEvents TopBarEvents() =>
            new HudTopBarEvents
            {
                Advance = weeks =>
                {
                    _theme?.PlayClick();
                    _session.AdvanceWeeks(weeks);
                },
                Tapped = OpenKenapa,
                Held = def => _summary.Show(QuickText(def)),
                OpenMore = () =>
                {
                    _theme?.PlayClick();
                    _drawer.Toggle();
                },
            };

        private string QuickText(HudIndicatorDef def)
        {
            string head = _topBar.SummaryOf(def);
            System.Collections.Generic.IReadOnlyList<CauseRow> rows = _readings.Rows(def);
            var lines = new System.Text.StringBuilder(head);
            foreach (
                CauseRow row in System.Linq.Enumerable.Take(
                    System.Linq.Enumerable.OrderByDescending(rows, item => System.Math.Abs(item.Impact)),
                    3
                )
            )
            {
                lines.Append("\n").Append(row.Label).Append("  ").Append(HudNumbers.Delta(def.format, row.Impact));
            }

            return lines.ToString();
        }

        private void OpenKenapa(HudIndicatorDef def)
        {
            _theme?.PlayClick();
            CloseOverlays();
            _screenCard.Close();
            _compare.Hide();
            _topBar.Select(def.id);
            _kenapa.Show(def);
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

        private void CloseOverlays()
        {
            _drawer?.Hide();
            _tooltip?.Hide();
            _summary?.Hide();
        }

        private void ToggleScreen(int index)
        {
            _theme?.PlayClick();
            if (_screenCard.IsOpen && _screenCard.Active == index)
            {
                _screenCard.Close();
                return;
            }

            OpenScreen(index);
        }

        private void OpenScreen(int index)
        {
            if (_kenapa.IsOpen)
            {
                _kenapa.Hide();
            }

            _compare.Hide();
            _screenCard.Open(index);
            _bottomBar.SetActive(index);
        }

        private void ShowAdvisor()
        {
            AdvisorSuggestion suggestion = _session.Sim?.Player.Advise(_session.PlayerCountryId);
            _drawer.Hide();
            _tooltip.ShowText(AdvisorText(suggestion));
        }

        private static string AdvisorText(AdvisorSuggestion suggestion) =>
            suggestion == null
                ? "PENASIHAT: Tidak ada tindakan mendesak saat ini."
                : $"PENASIHAT ({suggestion.Domain})\nSaran: {suggestion.ActionLabel}\n"
                    + $"Biaya Modal Politik: {suggestion.Cost:F2}\nPerkiraan Dampak: {suggestion.ScoreGain:+0.000;-0.000}\n"
                    + $"Horizon: {suggestion.HorizonYears} tahun";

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
                subtitle = $"Anda · #{player.Ranking.Rank}";
                _advisor.Show(player);
                _toast.Show(_session.LatestYear, player);
            }

            _topBar.Refresh(name, subtitle);
            if (_kenapa.IsOpen)
            {
                _kenapa.Show(_kenapa.Current);
            }

            if (_compare.IsOpen)
            {
                _compare.Refresh();
            }

            if (_screenCard.IsOpen)
            {
                _screenCard.RefreshBody();
            }

            _topBar.ModePicker.Refresh();
        }
    }
}
