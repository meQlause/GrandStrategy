using System;
using GS.Unity.Audio;
using GS.Unity.Map;
using GS.Unity.Sim;
using GS.Unity.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace GS.Unity
{
    public sealed class GameBootstrap : MonoBehaviour
    {
        private GameSession _session;
        private WorldMap25D _map;
        private MapCamera25D _cameraRig;
        private HudController _hud;
        private GameObject _statusOverlay;
        private Text _statusText;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureBootstrapped()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            Spawn();
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) => Spawn();

        private static void Spawn()
        {
            if (FindFirstObjectByType<GameBootstrap>() == null)
            {
                new GameObject("GrandStrategyBootstrap").AddComponent<GameBootstrap>();
            }
        }

        private void Start()
        {
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            Camera cam = EnsureCamera();
            Light sun = EnsureLight();
            EnsureEventSystem();

            var mapGo = new GameObject("WorldMap25D");
            _map = mapGo.AddComponent<WorldMap25D>();
            _map.Initialize();
            mapGo.AddComponent<HdTerrain>().Initialize(_map, cam);

            _cameraRig = gameObject.AddComponent<MapCamera25D>();
            _cameraRig.Initialize(_map, cam);

            _session = new GameSession();
            SoundBoard.Create(gameObject);
            BuildStatusOverlay();
            BuildMenu(sun);
        }

        private void BuildMenu(Light sun)
        {
            StartMenuController menu = gameObject.AddComponent<StartMenuController>();
            Action<string, long, string, bool> start = (scenario, seed, countryId, loadSave) =>
            {
                ShowStatus("Menyiapkan dunia tahun 2000...");
                StartCoroutine(
                    AndroidDataUnpacker.ResolveDirectory(
                        scenario,
                        dir => BeginCampaign(dir, seed, countryId, loadSave, sun),
                        ShowStatus,
                        err => ShowStatus("ERROR: " + err)
                    )
                );
            };
            menu.Initialize(_map.Table, start);
            if (MapCaptureMode.TryGetOutputDirectory(out string captureDirectory))
            {
                menu.Hide();
                start("data_world2000_subset", 1, "idn", false);
                gameObject.AddComponent<MapCaptureMode>().Initialize(_cameraRig, _map, _session, captureDirectory);
            }
        }

        private void BeginCampaign(string dir, long seed, string countryId, bool loadSave, Light sun)
        {
            try
            {
                _session.StartFromDirectory(dir, seed, countryId);
                if (loadSave)
                {
                    _session.QuickLoad();
                }

                LiveMapMarkers markers = gameObject.AddComponent<LiveMapMarkers>();
                markers.Initialize(_map, _session, sun);
                LivingWorld3D living = gameObject.AddComponent<LivingWorld3D>();
                living.Initialize(_map, _cameraRig, _session);
                _hud = gameObject.AddComponent<HudController>();
                _hud.Initialize(_session, _map, _cameraRig, markers, living, () => SceneManager.LoadScene(0));
                WarStageSetup.Attach(gameObject, _map, _cameraRig, _session);
                _cameraRig.CountryTapped += _hud.ShowCountryCard;
                _cameraRig.CountryLongPressed += entry => _hud.ShowExplainTooltip(entry.id, "stabilitas");
                if (_map.Table != null && _map.Table.TryById(_session.PlayerCountryId, out WorldCountryEntry start))
                {
                    _map.SetSelected(start.id);
                    _cameraRig.FocusOn(start.uvX, start.uvY, 0.35f);
                }

                HideStatus();
            }
            catch (Exception ex)
            {
                ShowStatus($"Gagal memuat kampanye:\n{ex.GetType().Name}: {ex.Message}");
                Debug.LogException(ex);
            }
        }

        private void BuildStatusOverlay()
        {
            var go = new GameObject("StatusCanvas", typeof(Canvas), typeof(CanvasScaler));
            go.transform.SetParent(transform, false);
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            RectTransform bg = UiFactory.BorderedPanel(go.transform, "Bg", UiPalette.Well);
            bg.anchorMin = new Vector2(0.18f, 0.36f);
            bg.anchorMax = new Vector2(0.82f, 0.64f);
            bg.offsetMin = Vector2.zero;
            bg.offsetMax = Vector2.zero;
            _statusText = UiFactory.Label(bg, "Text", string.Empty, 24, TextAnchor.MiddleCenter);
            UiFactory.Stretch(_statusText.rectTransform, 18f, 12f);
            _statusOverlay = go;
            _statusOverlay.SetActive(false);
        }

        private void ShowStatus(string message)
        {
            if (_statusOverlay != null && _statusText != null)
            {
                _statusText.text = message;
                _statusOverlay.SetActive(true);
            }
        }

        private void HideStatus()
        {
            if (_statusOverlay != null)
            {
                _statusOverlay.SetActive(false);
            }
        }

        private static Camera EnsureCamera()
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                var go = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
                go.tag = "MainCamera";
                cam = go.GetComponent<Camera>();
            }

            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.11f, 0.16f, 0.21f, 1f);
            cam.fieldOfView = 45f;
            cam.farClipPlane = 400f;
            return cam;
        }

        private static Light EnsureLight()
        {
            Light existing = FindFirstObjectByType<Light>();
            if (existing != null)
            {
                return existing;
            }

            var go = new GameObject("SunLight", typeof(Light));
            Light light = go.GetComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            go.transform.rotation = Quaternion.Euler(52f, -32f, 0f);
            return light;
        }

        private static void EnsureEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() == null)
            {
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            }
        }
    }
}
