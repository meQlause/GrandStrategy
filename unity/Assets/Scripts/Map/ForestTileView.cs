using UnityEngine;
using UnityEngine.Rendering;

namespace GS.Unity.Map
{
    internal sealed class ForestTileView
    {
        private readonly GameObject _root;
        private readonly MeshFilter _treeFilter;
        private readonly MeshRenderer _treeRenderer;
        private readonly MeshRenderer _floorRenderer;

        public ForestTileView(Transform parent, Mesh floorMesh)
        {
            _root = new GameObject("ForestTile", typeof(MeshFilter), typeof(MeshRenderer));
            _root.transform.SetParent(parent, false);
            _treeFilter = _root.GetComponent<MeshFilter>();
            _treeRenderer = _root.GetComponent<MeshRenderer>();
            Configure(_treeRenderer);
            GameObject floor = DecalGrid.Spawn("Floor", _root.transform, floorMesh, null);
            floor.SetActive(true);
            _floorRenderer = floor.GetComponent<MeshRenderer>();
            _root.SetActive(false);
        }

        public bool IsVisible => _root.activeSelf;

        public void Show(Vector3 position, float scale, Mesh trees, Material treeMaterial, Material floorMaterial)
        {
            _root.transform.SetPositionAndRotation(position, Quaternion.identity);
            _root.transform.localScale = Vector3.one * scale;
            _treeFilter.sharedMesh = trees;
            _treeRenderer.sharedMaterial = treeMaterial;
            _floorRenderer.sharedMaterial = floorMaterial;
            _root.SetActive(trees != null);
        }

        public void Hide()
        {
            if (_root.activeSelf)
            {
                _root.SetActive(false);
            }
        }

        private static void Configure(MeshRenderer renderer)
        {
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }
    }
}
