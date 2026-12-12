using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    public sealed class HdTerrain : MonoBehaviour
    {
        private const int ChildrenPerNode = 4;

        private readonly List<TerrainNode> _roots = new List<TerrainNode>();
        private readonly Plane[] _planes = new Plane[6];
        private TerrainHdSettings _settings;
        private HdTileCache _cache;
        private HdHeightSet _heights;
        private TerrainSurface _surface;
        private Camera _camera;
        private TileBinding _baseBinding;
        private float _tanHalfFov;
        private int _frame;

        public int LoadedTiles => _cache != null ? _cache.LoadedCount : 0;

        public void Initialize(WorldMap25D map, Camera cam)
        {
            _settings = TerrainHdSettings.Load();
            _camera = cam;
            TerrainShaderParams.Apply(_settings);
            map.BindTerrainGlobals();
            _baseBinding = LoadBaseBinding();
            _cache = new HdTileCache(this, _settings);
            _heights = new HdHeightSet();
            _heights.Add(map.Surface.Grid);
            _surface = map.Surface;
            SeaFrame.Build(transform, _settings.seaFrameExtent);
            StartCoroutine(Boot());
            for (int v = 0; v < HdTileFormat.RowsAtLevel1; v++)
            {
                for (int u = 0; u < HdTileFormat.TilesPerRowAtLevel1; u++)
                {
                    _roots.Add(new TerrainNode(transform, _surface, _heights.Get(1), new NodeAddress(1, u, v)));
                }
            }
        }

        private IEnumerator Boot()
        {
            yield return HdHeightLoader.LoadExternal(_cache.Roots, _settings.maxLevel, _heights);
            yield return _cache.LoadIndexes();
        }

        private static TileBinding LoadBaseBinding()
        {
            var planes = new Texture2D[HdTileFormat.PlaneCount];
            for (int i = 0; i < planes.Length; i++)
            {
                planes[i] = Resources.Load<Texture2D>($"Map/hd/L0_{i}");
            }

            return new TileBinding(planes, TileBinding.TransformFor(0, 0, 0));
        }

        private void LateUpdate()
        {
            if (_cache == null || _camera == null)
            {
                return;
            }

            _frame++;
            _tanHalfFov = Mathf.Tan(_camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            GeometryUtility.CalculateFrustumPlanes(_camera, _planes);
            for (int i = 0; i < _roots.Count; i++)
            {
                Resolve(_roots[i], _baseBinding);
            }

            _cache.Trim(_frame);
        }

        private void Resolve(TerrainNode node, TileBinding fallback)
        {
            if (!GeometryUtility.TestPlanesAABB(_planes, node.Bounds))
            {
                node.Hide();
                return;
            }

            int want = DesiredLevel(node);
            TileBinding own = OwnBinding(node, want, fallback);
            if (node.Level < want && node.Level < _settings.maxLevel && ChildrenReady(node))
            {
                node.Hide();
                for (int i = 0; i < ChildrenPerNode; i++)
                {
                    Resolve(node.Children[i], own);
                }

                return;
            }

            HideChildren(node);
            node.Show(own);
        }

        private TileBinding OwnBinding(TerrainNode node, int want, TileBinding fallback)
        {
            if (want >= node.Level)
            {
                _cache.Request(node.Level, node.TileU, node.TileV, _frame);
            }

            HdTile tile = _cache.Get(node.Level, node.TileU, node.TileV, _frame);
            if (tile == null)
            {
                return node.Level == 1 ? _baseBinding : fallback;
            }

            return new TileBinding(tile.Planes, TileBinding.TransformFor(node.Level, node.TileU, node.TileV));
        }

        private bool ChildrenReady(TerrainNode node)
        {
            if (!_heights.Has(node.Level + 1))
            {
                return false;
            }

            EnsureChildren(node);
            bool anyTile = false;
            bool ready = true;
            for (int i = 0; i < ChildrenPerNode; i++)
            {
                TerrainNode child = node.Children[i];
                if (!_cache.Exists(child.Level, child.TileU, child.TileV))
                {
                    continue;
                }

                anyTile = true;
                _cache.Request(child.Level, child.TileU, child.TileV, _frame);
                ready &= _cache.Get(child.Level, child.TileU, child.TileV, _frame) != null;
            }

            return anyTile && ready;
        }

        private void EnsureChildren(TerrainNode node)
        {
            if (node.Children != null)
            {
                return;
            }

            node.Children = new TerrainNode[ChildrenPerNode];
            for (int i = 0; i < ChildrenPerNode; i++)
            {
                NodeAddress address = node.Address.Child(i);
                node.Children[i] = new TerrainNode(transform, _surface, _heights.Get(address.Level), address);
            }
        }

        private static void HideChildren(TerrainNode node)
        {
            if (node.Children == null)
            {
                return;
            }

            for (int i = 0; i < node.Children.Length; i++)
            {
                node.Children[i].Hide();
            }
        }

        private int DesiredLevel(TerrainNode node)
        {
            float dist = Mathf.Sqrt(node.Bounds.SqrDistance(_camera.transform.position));
            float limit = 2f * Mathf.Max(dist, 0.01f) * _tanHalfFov / Screen.height * _settings.texelPixelRatio;
            for (int level = 0; level < _settings.maxLevel; level++)
            {
                float texel = WorldMap25D.MapWidth / TexelsAcross(level);
                if (texel <= limit)
                {
                    return level;
                }
            }

            return _settings.maxLevel;
        }

        private static float TexelsAcross(int level)
        {
            return level == 0 ? 4096f : HdTileFormat.CorePixels * HdTileFormat.TilesU(level);
        }
    }
}
