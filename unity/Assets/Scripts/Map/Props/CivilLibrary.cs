using UnityEngine;
using UnityEngine.Rendering;

namespace GS.Unity.Map
{
    internal sealed class CivilLibrary
    {
        private const int ShortIndexLimit = 65535;

        private readonly CivilCatalog _catalog = CivilCatalog.Load();
        private readonly CivilMaterials _materials;

        public CivilLibrary(UnitStyleConfig style, PropMaterials kit)
        {
            _materials = new CivilMaterials(_catalog, style, kit);
        }

        public PropMesh Load(string oldModel)
        {
            CivilEntry entry = _catalog.Replacing(oldModel);
            if (entry == null)
            {
                return null;
            }

            var lods = new PropMesh[UnitModel.LodCount];
            for (int lod = 0; lod < lods.Length; lod++)
            {
                lods[lod] = LoadLod(entry, lod);
                if (lods[lod] == null)
                {
                    return null;
                }
            }

            var skin = new CivilSkin(entry, lods, _materials);
            return new PropMesh(lods[0].Mesh, lods[0].Pre, skin);
        }

        private static PropMesh LoadLod(CivilEntry entry, int lod)
        {
            var prefab = Resources.Load<GameObject>(CivilCatalog.Folder + entry.id + "_lod" + lod);
            if (prefab == null)
            {
                return null;
            }

            GameObject temp = Object.Instantiate(prefab);
            temp.transform.SetPositionAndRotation(Vector3.zero, prefab.transform.rotation);
            Mesh mesh = Merge(temp, entry.id + "_lod" + lod);
            Object.Destroy(temp);
            return Fit(mesh, entry);
        }

        private static Mesh Merge(GameObject root, string name)
        {
            MeshFilter[] filters = root.GetComponentsInChildren<MeshFilter>(true);
            var pieces = new CombineInstance[filters.Length];
            int vertices = 0;
            for (int index = 0; index < filters.Length; index++)
            {
                pieces[index].mesh = filters[index].sharedMesh;
                pieces[index].transform = filters[index].transform.localToWorldMatrix;
                vertices += filters[index].sharedMesh.vertexCount;
            }

            var merged = new Mesh { name = name };
            merged.indexFormat = vertices > ShortIndexLimit ? IndexFormat.UInt32 : IndexFormat.UInt16;
            merged.CombineMeshes(pieces, true, true);
            return merged;
        }

        private static PropMesh Fit(Mesh mesh, CivilEntry entry)
        {
            Vector3 size = mesh.bounds.size;
            float scale = entry.length / Mathf.Max(size.x, size.z);
            Quaternion yaw = Quaternion.Euler(0f, entry.yawOffset, 0f);
            return new PropMesh(mesh, Matrix4x4.Scale(Vector3.one * scale) * Matrix4x4.Rotate(yaw));
        }
    }
}
