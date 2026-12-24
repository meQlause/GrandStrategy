using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class UnitModel
    {
        public const int LodCount = 3;
        private const string Folder = "Models/Units/";

        private readonly PropMesh[] _lods = new PropMesh[LodCount];
        private readonly Texture2D[][] _maps = new Texture2D[LodCount][];

        private readonly UnitModelConfig _config;

        public UnitModel(UnitModelConfig config)
        {
            _config = config;
            Id = config.id;
            Length = config.length;
        }

        public string Id { get; }
        public float Length { get; }

        public PropMesh Lod(int index) => _lods[index] ??= LoadMesh(StemOf(index), _config);

        public Texture2D Map(int lod, UnitMap map) => (_maps[lod] ??= LoadMaps(StemOf(lod)))[(int)map];

        private static Texture2D[] LoadMaps(string stem)
        {
            return new[]
            {
                Resources.Load<Texture2D>(stem + "_mask"),
                Resources.Load<Texture2D>(stem + "_normal"),
                Resources.Load<Texture2D>(stem + "_ao"),
                Resources.Load<Texture2D>(stem + "_matid"),
            };
        }

        private string StemOf(int lod) => Folder + Id + "_lod" + lod;

        private static PropMesh LoadMesh(string path, UnitModelConfig config)
        {
            var prefab = Resources.Load<GameObject>(path);
            if (prefab == null)
            {
                return null;
            }

            GameObject temp = Object.Instantiate(prefab);
            Mesh mesh = UnitMeshMerger.Merge(temp, path);
            Object.Destroy(temp);
            Vector3 size = mesh.bounds.size;
            float fit = config.length / Mathf.Max(size.x, size.z);
            Quaternion yaw = Quaternion.Euler(0f, config.yawOffset, 0f);
            return new PropMesh(mesh, Matrix4x4.Scale(Vector3.one * fit) * Matrix4x4.Rotate(yaw));
        }
    }

    internal enum UnitMap
    {
        Mask = 0,
        Normal = 1,
        Ao = 2,
        MatId = 3,
    }
}
