using UnityEngine;

namespace GS.Unity.Map
{
    public sealed class TerrainNode
    {
        private static readonly string[] LandProps =
        {
            "_TileLc0",
            "_TileLc1",
            "_TileShade",
            "_TileTerrain",
            "_TileInk",
        };

        private readonly Transform _parent;
        private readonly TerrainSurface _surface;
        private readonly HdHeightGrid _heights;
        private GameObject _root;
        private GameObject _landObject;
        private Material _land;
        private Material _sea;
        private Texture2D[] _bound;
        private Vector4 _boundTransform;

        public TerrainNode(Transform parent, TerrainSurface surface, HdHeightGrid heights, NodeAddress address)
        {
            _parent = parent;
            _surface = surface;
            _heights = heights;
            Address = address;
            Bounds = TerrainChunkMesh.LandBounds(address);
        }

        public NodeAddress Address { get; }
        public int Level => Address.Level;
        public int TileU => Address.TileU;
        public int TileV => Address.TileV;
        public Bounds Bounds { get; }
        public TerrainNode[] Children { get; set; }
        public GameObject LandObject => _landObject;

        public void Build()
        {
            if (_root != null)
            {
                return;
            }

            _root = new GameObject($"Node_L{Level}_{TileU}_{TileV}");
            _root.transform.SetParent(_parent, false);
            Mesh landMesh = TerrainChunkMesh.BuildLand(_surface, _heights, Address);
            _land = Spawn("Land", landMesh, "Map/AtlasTerrainHD", out _landObject);
            _sea = Spawn("Sea", TerrainChunkMesh.BuildSea(Address), "Map/AtlasOcean3D", out _);
            _root.SetActive(false);
        }

        public void Show(TileBinding binding)
        {
            Build();
            if (!_root.activeSelf)
            {
                _root.SetActive(true);
            }

            if (_bound == binding.Planes && _boundTransform == binding.Transform)
            {
                return;
            }

            _bound = binding.Planes;
            _boundTransform = binding.Transform;
            for (int i = 0; i < LandProps.Length; i++)
            {
                _land.SetTexture(LandProps[i], binding.Planes[i]);
            }

            _land.SetVector("_TileXform", binding.Transform);
            _sea.SetTexture("_TileTerrain", binding.Planes[HdTileFormat.PlaneCount - 2]);
            _sea.SetVector("_TileXform", binding.Transform);
        }

        public void Hide()
        {
            if (_root != null && _root.activeSelf)
            {
                _root.SetActive(false);
            }

            if (Children != null)
            {
                for (int i = 0; i < Children.Length; i++)
                {
                    Children[i].Hide();
                }
            }
        }

        private Material Spawn(string label, Mesh mesh, string shaderPath, out GameObject spawned)
        {
            var go = new GameObject(label, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(_root.transform, false);
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            var material = new Material(Resources.Load<Shader>(shaderPath));
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
            spawned = go;
            return material;
        }
    }
}
