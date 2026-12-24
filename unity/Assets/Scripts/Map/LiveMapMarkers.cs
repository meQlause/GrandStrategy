using System.Collections.Generic;
using GS.Sim;
using GS.Unity.Sim;
using UnityEngine;

namespace GS.Unity.Map
{
    public sealed class LiveMapMarkers : MonoBehaviour
    {
        private const float ReferenceDistance = 60f;
        private const float MinDistanceScale = 0.05f;
        private const float PinHover = 1.2f;
        private const float BeaconBaseScale = 1.15f;

        private readonly Dictionary<string, GameObject> _warBeacons = new Dictionary<string, GameObject>();
        private WorldMap25D _map;
        private GameSession _session;
        private Light _sun;
        private Material _warMat;
        private Material _powerMat;
        private readonly List<GameObject> _powerPins = new List<GameObject>();
        private readonly List<float> _pinBaseScales = new List<float>();
        private readonly List<Vector3> _pinGround = new List<Vector3>();
        private readonly Dictionary<string, Vector3> _beaconGround = new Dictionary<string, Vector3>();
        private Camera _camera;
        private YearSnapshotEventArgs _shownYear;

        public bool LowGraphicsMode { get; set; }
        public bool HasWarBeacons { get; private set; } = true;

        public void HideWarBeacons()
        {
            HasWarBeacons = false;
            RefreshMarkers();
        }

        public void Initialize(WorldMap25D map, GameSession session, Light sun)
        {
            _map = map;
            _session = session;
            _sun = sun;
            _camera = Camera.main;
            Shader sh = Resources.Load<Shader>("Map/AtlasMarkerUnlit");
            if (sh != null)
            {
                _warMat = new Material(sh) { color = new Color(0.84f, 0.16f, 0.12f, 1f) };
                _powerMat = new Material(sh) { color = new Color(0.86f, 0.64f, 0.16f, 1f) };
            }

            _session.StateChanged += FollowYear;
            RefreshMarkers();
        }

        private void Update()
        {
            float distanceScale = ComputeDistanceScale();
            for (int i = 0; i < _powerPins.Count; i++)
            {
                _powerPins[i].transform.localScale = Vector3.one * (_pinBaseScales[i] * distanceScale);
                _powerPins[i].transform.position = _pinGround[i] + Vector3.up * (PinHover * distanceScale);
            }

            if (LowGraphicsMode)
            {
                return;
            }

            float pulse = 1.0f + 0.22f * Mathf.Sin(Time.unscaledTime * 4.5f);
            foreach (KeyValuePair<string, GameObject> pair in _warBeacons)
            {
                GameObject beacon = pair.Value;
                if (beacon.activeSelf)
                {
                    Vector3 scale = new Vector3(0.55f, BeaconBaseScale, 0.55f) * (pulse * distanceScale);
                    beacon.transform.localScale = scale;
                    beacon.transform.position = _beaconGround[pair.Key] + Vector3.up * scale.y;
                }
            }

            RotateSun();
        }

        private float ComputeDistanceScale()
        {
            if (_camera == null)
            {
                return 1f;
            }

            return Mathf.Clamp(_camera.transform.position.y / ReferenceDistance, MinDistanceScale, 1f);
        }

        private void RotateSun()
        {
            if (_sun == null || _session == null)
            {
                return;
            }

            float angle = (float)(_session.Date % 52.0) * (360f / 52f);
            _sun.transform.rotation = Quaternion.Euler(
                48f + 12f * Mathf.Sin(angle * Mathf.Deg2Rad),
                -32f + angle * 0.15f,
                0f
            );
        }

        private void FollowYear()
        {
            if (_shownYear != _session.LatestYear)
            {
                RefreshMarkers();
            }
        }

        private void RefreshMarkers()
        {
            _shownYear = _session.LatestYear;
            if (_map == null || _map.Table == null || _session.LatestYear == null)
            {
                return;
            }

            foreach (GameObject beacon in _warBeacons.Values)
            {
                beacon.SetActive(false);
            }

            for (int i = 0; i < _powerPins.Count; i++)
            {
                _powerPins[i].SetActive(false);
            }

            int pinIdx = 0;
            foreach (CountrySnapshot snap in _session.LatestYear.Countries)
            {
                if (!_map.Table.TryById(snap.CountryId, out WorldCountryEntry entry))
                {
                    continue;
                }

                Vector3 pos = _map.UvToWorld(entry.uvX, entry.uvY);
                pos.y = Mathf.Max(pos.y, TerrainSurface.WaterLevel);
                if (snap.War.AtWar && HasWarBeacons)
                {
                    GameObject beacon = GetOrCreateWarBeacon(snap.CountryId);
                    _beaconGround[snap.CountryId] = pos;
                    beacon.transform.position = pos + Vector3.up * beacon.transform.localScale.y;
                    beacon.SetActive(true);
                }

                if (snap.Ranking.Rank > 0 && snap.Ranking.Rank <= 10)
                {
                    GameObject pin = GetOrCreatePowerPin(pinIdx++);
                    _pinGround[pinIdx - 1] = pos;
                    _pinBaseScales[pinIdx - 1] = snap.Ranking.Rank <= 3 ? 0.85f : 0.55f;
                    pin.SetActive(true);
                }
            }
        }

        private GameObject GetOrCreateWarBeacon(string id)
        {
            if (!_warBeacons.TryGetValue(id, out GameObject go))
            {
                go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                go.name = "WarBeacon_" + id;
                go.transform.SetParent(transform, false);
                Destroy(go.GetComponent<Collider>());
                go.GetComponent<MeshRenderer>().sharedMaterial = _warMat;
                _warBeacons[id] = go;
            }

            return go;
        }

        private GameObject GetOrCreatePowerPin(int index)
        {
            while (_powerPins.Count <= index)
            {
                GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                go.name = "PowerPin_" + _powerPins.Count;
                go.transform.SetParent(transform, false);
                Destroy(go.GetComponent<Collider>());
                go.GetComponent<MeshRenderer>().sharedMaterial = _powerMat;
                _powerPins.Add(go);
                _pinBaseScales.Add(0.55f);
                _pinGround.Add(Vector3.zero);
            }

            return _powerPins[index];
        }
    }
}
