using System.Collections.Generic;
using GS.Sim;
using GS.Unity.Sim;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CityLayer
    {
        private const int TierCount = 3;
        private const string FutureStyle = "future";

        private readonly List<WorldCityEntry> _cities = WorldCityTable.Load();
        private readonly List<Vector3> _positions = new List<Vector3>();
        private readonly List<CitySlot> _pool = new List<CitySlot>();
        private readonly List<int> _shown = new List<int>();
        private readonly List<CitySlot> _spare = new List<CitySlot>();
        private readonly CityWindow _window = new CityWindow();
        private readonly KitAssets _assets;
        private readonly CityKitConfig _config;
        private readonly CityStyles _styles;
        private readonly CityGrowth _growth;
        private readonly PropGrounding _grounding;
        private readonly GroundingSettings _settings;
        private readonly GameSession _session;
        private readonly Material _patchMaterial;
        private readonly FutureStyleRule _future;
        private readonly ViewCull _cull;
        private readonly CivilTowns _towns;

        public CityLayer(CityLayerContext context)
        {
            _assets = context.Assets;
            _config = _assets.Config.city;
            _styles = new CityStyles(_config);
            _growth = new CityGrowth(_config);
            _grounding = context.Grounding;
            _settings = context.Settings;
            _session = context.Session;
            _future = context.Future;
            _cull = context.Cull;
            _towns = new CivilTowns(_assets.Config, UnitStyleConfig.Load());
            foreach (WorldCityEntry city in _cities)
            {
                _positions.Add(context.Map.UvToWorld(city.uvX, city.uvY));
            }

            _patchMaterial = _assets.CreateCityDecalMaterial();
            BuildPool(context);
        }

        public IReadOnlyList<WorldCityEntry> Cities => _cities;
        public IReadOnlyList<Vector3> Positions => _positions;
        public int NearCount => _shown.Count;

        public int NearIndex(int slot)
        {
            return _shown[slot];
        }

        public bool IsGroundOnly { get; set; }

        public void Select(Rect window)
        {
            _window.Collect(_positions, window, window);
            _window.Nearest(_positions, window.center, _pool.Count, _shown);
        }

        public void Refresh(float zoom)
        {
            int level = KitLevels.Pick(_config.levels, zoom);
            _window.Collect(_positions, _cull.Padded, _cull.Ground);
            _shown.Clear();
            _spare.Clear();
            foreach (CitySlot slot in _pool)
            {
                KeepOrFree(slot, level);
            }

            FillSpare(level);
            _shown.Sort((left, right) => _window.KeyOf(left).CompareTo(_window.KeyOf(right)));
        }

        public void HideAll()
        {
            foreach (CitySlot slot in _pool)
            {
                if (slot.Root.activeSelf)
                {
                    slot.Root.SetActive(false);
                }
            }
        }

        private void BuildPool(CityLayerContext context)
        {
            int size = KitLevels.PickProfile(_assets.Config.forest.profiles, ProfileMode.IsMobile).maxCities;
            for (int index = 0; index < size; index++)
            {
                Material material = _assets.CreateCityMaterial();
                var slot = new CitySlot(context, index, material, _patchMaterial);
                slot.Root.SetActive(false);
                _pool.Add(slot);
            }
        }

        private void KeepOrFree(CitySlot slot, int level)
        {
            if (slot.Root.activeSelf && _window.Has(slot.BoundIndex))
            {
                Bind(slot, slot.BoundIndex, level);
                _shown.Add(slot.BoundIndex);
                return;
            }

            _spare.Add(slot);
        }

        private void FillSpare(int level)
        {
            int next = 0;
            for (int rank = 0; rank < _window.Count && next < _spare.Count; rank++)
            {
                int city = _window.IndexAt(rank);
                if (!_shown.Contains(city))
                {
                    Bind(_spare[next++], city, level);
                    _shown.Add(city);
                }
            }

            for (; next < _spare.Count; next++)
            {
                _spare[next].Root.SetActive(false);
            }
        }

        private void Bind(CitySlot slot, int cityIndex, int level)
        {
            WorldCityEntry city = _cities[cityIndex];
            CountrySnapshot snapshot = _session?.ReadCountry(city.countryId);
            int aiLevel = snapshot != null ? snapshot.AiState.AiLevel : 0;
            int tier = Mathf.Clamp(city.tier - 1 + (aiLevel >= 3 ? 1 : 0), 0, TierCount - 1);
            int state = level * TierCount + tier;
            if (slot.BoundIndex != cityIndex || slot.BoundState != state)
            {
                Ground(slot, cityIndex, level, tier);
                slot.BoundIndex = cityIndex;
                slot.BoundState = state;
            }

            slot.SetKitVisible(!IsGroundOnly);
            if (!IsGroundOnly)
            {
                Dress(slot, _future.Applies(snapshot) ? FutureStyle : _styles.StyleOf(city.countryId), tier);
            }

            slot.SetGrowth(_growth.Of(tier, snapshot));
            slot.Root.SetActive(true);
        }

        private void Dress(CitySlot slot, string style, int tier)
        {
            string key =
                "city_" + style + "_" + _config.tierModels[Mathf.Clamp(tier, 0, _config.tierModels.Length - 1)];
            CivilTown town = _towns.Find(key, tier);
            if (town != null)
            {
                slot.ShowTown(town, _towns);
                return;
            }

            slot.ShowKit(style + tier, _assets.CityPrefab(style, tier), _config);
        }

        private void Ground(CitySlot slot, int cityIndex, int level, int tier)
        {
            Vector3 center = _positions[cityIndex];
            float scale = _config.levels[level].scale;
            float radius = _config.tierRadiusKit[tier] * scale;
            PropPlacement anchor = _grounding.Resolve(center, _settings.CitySearchRadius, _settings.CityClearance);
            slot.Place(anchor, center, scale, cityIndex * 97 % 360);
            slot.SetSnap(_config.snapKit * scale);
            PlacePatch(slot.Patch, anchor, radius * _config.patchRadiusFactor);
        }

        private static void PlacePatch(GameObject patch, PropPlacement anchor, float radius)
        {
            patch.SetActive(anchor.IsValid);
            patch.transform.SetPositionAndRotation(anchor.Position, Quaternion.identity);
            patch.transform.localScale = Vector3.one * radius;
        }
    }
}
