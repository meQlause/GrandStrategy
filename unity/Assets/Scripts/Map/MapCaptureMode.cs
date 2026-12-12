using System;
using System.Collections;
using System.IO;
using GS.Unity.Sim;
using UnityEngine;

namespace GS.Unity.Map
{
    public sealed class MapCaptureMode : MonoBehaviour
    {
        private const string ArgumentName = "-gs-capture";
        private const string YearsArgument = "-gs-years";
        private const string ShotsArgument = "-gs-shots";
        private const int WeeksPerYear = 52;
        private const float SettleSeconds = 10f;
        private const int FramesPerShot = 12;
        private const float StreamSeconds = 3f;
        private const float TraceSeconds = 1.2f;

        private static readonly CaptureShot[] Shots =
        {
            new CaptureShot("z100_world", new Vector2(0.5f, 0.5f), 1f, string.Empty),
        };

        private GameSession _session;
        private CaptureShot[] _shots = Shots;
        private MapCamera25D _camera;
        private WorldMap25D _map;
        private string _outputDirectory;

        public static bool TryGetOutputDirectory(out string directory)
        {
            string[] args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, ArgumentName);
            directory = index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
            return directory != null;
        }

        public void Initialize(MapCamera25D cameraRig, WorldMap25D map, GameSession session, string outputDirectory)
        {
            _session = session;
            _shots = LoadShots();
            _camera = cameraRig;
            _map = map;
            _outputDirectory = outputDirectory;
            Directory.CreateDirectory(outputDirectory);
            StartCoroutine(RunShots());
        }

        private IEnumerator RunShots()
        {
            yield return new WaitForSecondsRealtime(SettleSeconds);
            var living = GetComponent<LivingWorld3D>();
            int years = ReadIntArgument(YearsArgument);
            for (int year = 0; year < years; year++)
            {
                _session.AdvanceWeeks(WeeksPerYear);
                yield return null;
            }

            foreach (Canvas canvas in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
            {
                canvas.enabled = false;
            }

            Debug.Log("CAPTURE_YEAR " + _session.FormattedDate());
            Debug.Log(CaptureTiers.Describe(_session.LatestYear));
            Debug.Log(living.RunAudit());
            foreach (CaptureShot shot in _shots)
            {
                yield return ShootOne(shot, living);
            }

            yield return new WaitForSecondsRealtime(1f);
            Application.Quit();
        }

        private IEnumerator ShootOne(CaptureShot shot, LivingWorld3D living)
        {
            Vector2 spot = ResolveFocus(shot, living);
            _camera.FocusOn(spot.x, spot.y, shot.Zoom);
            if (!string.IsNullOrEmpty(shot.Focus))
            {
                living.BeginTrace();
                yield return new WaitForSecondsRealtime(TraceSeconds);
                if (living.FinishTrace(shot.Focus, out Vector3 found))
                {
                    Vector2 next = ToUv(found);
                    _camera.FocusOn(next.x, next.y, shot.Zoom);
                    Debug.Log("FOCUS_FINAL " + shot.Name + " world=" + found.x + "," + found.z);
                }
            }

            for (int frame = 0; frame < FramesPerShot; frame++)
            {
                yield return null;
            }

            yield return new WaitForSecondsRealtime(StreamSeconds);
            yield return new WaitForEndOfFrame();
            SaveScreen(shot.Name);
            yield return MapCapturePerf.Sample(shot.Name);
            Debug.Log("KIT_SHOT " + shot.Name + " " + living.Describe());
        }

        private static Vector2 ToUv(Vector3 world)
        {
            return new Vector2(world.x / WorldMap25D.MapWidth + 0.5f, world.z / WorldMap25D.MapHeight + 0.5f);
        }

        private Vector2 ResolveFocus(CaptureShot shot, LivingWorld3D living)
        {
            var spot = new Vector2(shot.UvX, shot.UvY);
            if (string.IsNullOrEmpty(shot.Focus))
            {
                return spot;
            }

            if (!living.Locate(shot.Focus, _map.UvToWorld(shot.UvX, shot.UvY), shot.Zoom, out Vector3 found))
            {
                Debug.Log("FOCUS_MISS " + shot.Name + " " + shot.Focus);
                return spot;
            }

            Debug.Log("FOCUS_HIT " + shot.Name + " " + shot.Focus + " world=" + found.x + "," + found.z);
            return ToUv(found);
        }

        private static int ReadIntArgument(string name)
        {
            string[] args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, name);
            return index >= 0 && index + 1 < args.Length && int.TryParse(args[index + 1], out int value) ? value : 0;
        }

        private static CaptureShot[] LoadShots()
        {
            string[] args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, ShotsArgument);
            if (index < 0 || index + 1 >= args.Length || !File.Exists(args[index + 1]))
            {
                return Shots;
            }

            CaptureShotList list = JsonUtility.FromJson<CaptureShotList>(File.ReadAllText(args[index + 1]));
            var shots = new CaptureShot[list.shots.Length];
            for (int shot = 0; shot < shots.Length; shot++)
            {
                CaptureShotEntry entry = list.shots[shot];
                shots[shot] = new CaptureShot(entry.name, new Vector2(entry.uvX, entry.uvY), entry.zoom, entry.focus);
            }

            return shots;
        }

        private void SaveScreen(string shotName)
        {
            var texture = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0f, 0f, Screen.width, Screen.height), 0, 0);
            texture.Apply();
            File.WriteAllBytes(Path.Combine(_outputDirectory, shotName + ".png"), texture.EncodeToPNG());
            Destroy(texture);
        }

        [Serializable]
        private sealed class CaptureShotEntry
        {
            public string name;
            public float uvX;
            public float uvY;
            public float zoom;
            public string focus;
        }

        [Serializable]
        private sealed class CaptureShotList
        {
            public CaptureShotEntry[] shots;
        }

        private readonly struct CaptureShot
        {
            public CaptureShot(string name, Vector2 spot, float zoom, string focus)
            {
                Name = name;
                UvX = spot.x;
                UvY = spot.y;
                Zoom = zoom;
                Focus = focus;
            }

            public string Name { get; }
            public float UvX { get; }
            public float UvY { get; }
            public float Zoom { get; }
            public string Focus { get; }
        }
    }
}
