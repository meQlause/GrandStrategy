using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class UnitModel
    {
        public const int LodCount = 3;
        private const string Folder = "Models/Units/";

        private readonly PropMesh[] _lods = new PropMesh[LodCount];
        private readonly Texture2D[][] _maps = new Texture2D[LodCount][];

        private UnitModel(UnitModelConfig config)
        {
            Id = config.id;
            Length = config.length;
        }

        public string Id { get; }
        public float Length { get; }

        public PropMesh Lod(int index) => _lods[index];

        public Texture2D Map(int lod, UnitMap map) => _maps[lod][(int)map];

        public static UnitModel Load(UnitModelConfig config)
        {
            var model = new UnitModel(config);
            for (int lod = 0; lod < LodCount; lod++)
            {
                string stem = Folder + config.id + "_lod" + lod;
                model._lods[lod] = LoadMesh(stem, config);
                model._maps[lod] = new[]
                {
                    Resources.Load<Texture2D>(stem + "_mask"),
                    Resources.Load<Texture2D>(stem + "_normal"),
                    Resources.Load<Texture2D>(stem + "_ao"),
                    Resources.Load<Texture2D>(stem + "_matid"),
                };
            }

            return model;
        }

        private static PropMesh LoadMesh(string path, UnitModelConfig config)
        {
            GameObject temp = Object.Instantiate(Resources.Load<GameObject>(path));
            MeshFilter filter = temp.GetComponentInChildren<MeshFilter>(true);
            Matrix4x4 node = filter.transform.localToWorldMatrix;
            Mesh mesh = filter.sharedMesh;
            Object.Destroy(temp);
            Vector3 size = new PropMesh(mesh, node).Bounds.size;
            float fit = config.length / Mathf.Max(size.x, size.z);
            Quaternion yaw = Quaternion.Euler(0f, config.yawOffset, 0f);
            return new PropMesh(mesh, Matrix4x4.Scale(Vector3.one * fit) * Matrix4x4.Rotate(yaw) * node);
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
