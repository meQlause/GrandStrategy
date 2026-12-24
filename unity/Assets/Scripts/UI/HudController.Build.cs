using GS.Unity.Map;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    public sealed partial class HudController
    {
        private void BuildCanvas()
        {
            var canvasGo = new GameObject("HudCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(HudRaycaster));
            canvasGo.transform.SetParent(transform, false);
            canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            _raycaster = canvasGo.GetComponent<HudRaycaster>();
            Transform root = SafeRoot(canvasGo.transform);
            _readings = new HudReadings(_session);
            _summary = new QuickSummary(root);
            BuildPanels(root);
            _tooltip.Build(root);
            _panels.World = new WorldPanelsController(root, _session, _map, _camera, ShowCountryCard);
            var context = new PauseContext
            {
                Session = _session,
                Theme = _theme,
                Markers = _markers,
                LivingWorld = _livingWorld,
                ReturnToMenu = _onReturnToMenu,
            };
            _panels.Campaign = new CampaignPanelsController(root, _map, context);
            _panels.Chronicle = new ChroniclePanelController(root, _session);
            WindowStack stack = root.gameObject.AddComponent<WindowStack>();
            stack.Dock = root.Find("BottomBar");
            stack.IsHeld = () => _session.IsBusy;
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
            _topBar.Build(root, TopBarEvents());
            _bottomBar = new HudBottomBar();
            _bottomBar.Build(root, BottomBarEvents());
            _chrome = new HudChrome(root, ChromeSetup(root));
            _panels.MapMode = () => _chrome.ModePicker.Toggle();
            _screens = new HudScreens(root, ScreensSetup());
            _tooltip = new HudTooltipPanel(_session);
            _drawer = new HudDrawer(_session, _panels, CloseEverything, ShowAdvisor);
            _drawer.Build(root);
            BuildSheets(root);
        }

        private void BuildSheets(Transform root)
        {
            var setup = new HudSheetsSetup
            {
                Session = _session,
                Map = _map,
                Readings = _readings,
                Refresh = Refresh,
            };
            _sheets = new HudSheets(root, setup);
            _sheets.Kenapa.Closed = () => _topBar.Select(string.Empty);
            _sheets.Kenapa.OpenLevers = OpenLevers;
        }
    }
}
