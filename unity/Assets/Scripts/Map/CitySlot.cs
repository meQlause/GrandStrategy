using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CitySlot
    {
        private readonly Dictionary<string, GameObject> _kits = new Dictionary<string, GameObject>();
        private readonly Dictionary<string, Material[]> _townLooks = new Dictionary<string, Material[]>();
        private Material[] _look;
        private float _growth = 1f;
        private readonly Material _material;
        private readonly Transform _holder;
        private GameObject _current;

        public CitySlot(CityLayerContext context, int index, Material material, Material patchMaterial)
        {
            Root = new GameObject("KitCity_" + index);
            Root.transform.SetParent(context.Parent, false);
            _holder = new GameObject("Kit").transform;
            _holder.SetParent(Root.transform, false);
            _material = material;
            Patch = DecalGrid.Spawn("CityGround", Root.transform, context.DecalMesh, patchMaterial);
            Phase = index * 0.41f;
        }

        public GameObject Root { get; }
        public GameObject Patch { get; }
        public float Phase { get; }
        public int BoundIndex { get; set; } = -1;
        public int BoundState { get; set; } = -1;

        public void Place(PropPlacement anchor, Vector3 fallback, float scale, float yaw)
        {
            Root.transform.position = anchor.IsValid ? anchor.Position : fallback;
            _holder.localScale = Vector3.one * scale;
            _holder.localRotation = Quaternion.Euler(0f, yaw, 0f);
        }

        public void ShowKit(string key, GameObject prefab, CityKitConfig config)
        {
            if (!_kits.TryGetValue(key, out GameObject kit))
            {
                kit = prefab != null ? CreateKit(prefab, config) : null;
                _kits[key] = kit;
            }

            _look = null;
            Swap(kit);
        }

        private void Swap(GameObject kit)
        {
            if (_current != kit && _current != null)
            {
                _current.SetActive(false);
            }

            _current = kit;
            if (kit != null)
            {
                kit.SetActive(true);
            }
        }

        public void ShowTown(CivilTown town, CivilTowns towns)
        {
            if (!_kits.TryGetValue(town.Name, out GameObject kit))
            {
                Material[] look = System.Array.ConvertAll(town.Materials, item => new Material(item));
                kit = towns.Spawn(town, _holder, look);
                _kits[town.Name] = kit;
                _townLooks[town.Name] = look;
            }

            Swap(kit);
            _look = _townLooks[town.Name];
        }

        public void SetGrowth(float growth)
        {
            _growth = growth;
            _material.SetFloat("_Growth", growth);
            foreach (Material material in _look ?? System.Array.Empty<Material>())
            {
                material.SetFloat("_Growth", _growth);
            }
        }

        public void SetKitVisible(bool isVisible)
        {
            if (_holder.gameObject.activeSelf != isVisible)
            {
                _holder.gameObject.SetActive(isVisible);
            }
        }

        public void SetSnap(float snap)
        {
            _material.SetFloat("_SnapSize", snap);
        }

        private GameObject CreateKit(GameObject prefab, CityKitConfig config)
        {
            GameObject kit = Object.Instantiate(prefab, _holder);
            kit.transform.localPosition = Vector3.zero;
            kit.transform.localRotation = Quaternion.identity;
            kit.transform.localScale = Vector3.one;
            foreach (MeshRenderer renderer in kit.GetComponentsInChildren<MeshRenderer>(true))
            {
                renderer.sharedMaterial = _material;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;
            }

            ApplyLodThresholds(kit.GetComponent<LODGroup>(), config);
            return kit;
        }

        private static void ApplyLodThresholds(LODGroup group, CityKitConfig config)
        {
            if (group == null)
            {
                return;
            }

            LOD[] lods = group.GetLODs();
            lods[0].screenRelativeTransitionHeight = config.lod0Screen;
            lods[lods.Length - 1].screenRelativeTransitionHeight = config.lod1Screen;
            group.SetLODs(lods);
        }
    }
}
