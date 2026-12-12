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
        private readonly List<(int index, float distSq)> _near = new List<(int, float)>();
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
            foreach (WorldCityEntry city in _cities)
            {
                _positions.Add(context.Map.UvToWorld(city.uvX, city.uvY));
            }

            _patchMaterial = _assets.CreateCityDecalMaterial();
            BuildPool(context);
        }

        public IReadOnlyList<WorldCityEntry> Cities => _cities;
        public IReadOnlyList<Vector3> Positions => _positions;
        public int NearCount => Mathf.Min(_near.Count, _pool.Count);

        public int NearIndex(int slot)
        {
            return _near[slot].index;
        }

        public void Select(Vector3 center)
        {
            CollectNear(center);
        }

        public void Refresh(Vector3 center, float zoom)
        {
            CollectNear(center);
            int level = KitLevels.Pick(_config.levels, zoom);
            RemoveOffscreen(
                _config.levels[level].scale * _config.tierRadiusKit[TierCount - 1] * _config.patchRadiusFactor
            );
            for (int index = 0; index < _pool.Count; index++)
            {
                if (index >= _near.Count)
                {
                    _pool[index].Root.SetActive(false);
                    continue;
                }

                Bind(_pool[index], _near[index].index, level);
            }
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
            for (int index = 0; index < _config.poolSize; index++)
            {
                Material material = _assets.CreateCityMaterial();
                var slot = new CitySlot(context, index, material, _patchMaterial);
                slot.Root.SetActive(false);
                _pool.Add(slot);
            }
        }

        private void CollectNear(Vector3 center)
        {
            _near.Clear();
            float maxSq = _config.searchRadius * _config.searchRadius;
            for (int index = 0; index < _cities.Count; index++)
            {
                float dx = _positions[index].x - center.x;
                float dz = _positions[index].z - center.z;
                if (dx * dx + dz * dz <= maxSq)
                {
                    _near.Add((index, dx * dx + dz * dz));
                }
            }

            _near.Sort((left, right) => left.distSq.CompareTo(right.distSq));
        }

        private void RemoveOffscreen(float radius)
        {
            _near.RemoveAll(entry => !_cull.Sees(_positions[entry.index], radius));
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

            string style = _future.Applies(snapshot) ? FutureStyle : _styles.StyleOf(city.countryId);
            slot.ShowKit(style + tier, _assets.CityPrefab(style, tier), _config);
            slot.SetGrowth(_growth.Of(tier, snapshot));
            slot.Root.SetActive(true);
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
