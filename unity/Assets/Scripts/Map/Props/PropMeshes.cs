using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class PropMeshes
    {
        private const string Folder = "Models/PropKit/";

        private readonly Dictionary<string, PropMesh> _cache = new Dictionary<string, PropMesh>();

        public PropMesh Get(string model)
        {
            if (string.IsNullOrEmpty(model))
            {
                return null;
            }

            if (!_cache.TryGetValue(model, out PropMesh found))
            {
                found = Load(model);
                _cache[model] = found;
            }

            return found;
        }

        private static PropMesh Load(string model)
        {
            var prefab = Resources.Load<GameObject>(Folder + model);
            if (prefab == null)
            {
                return null;
            }

            GameObject temp = Object.Instantiate(prefab);
            Matrix4x4 pre = Matrix4x4.identity;
            Mesh mesh = null;
            foreach (MeshFilter filter in temp.GetComponentsInChildren<MeshFilter>(true))
            {
                if (mesh == null && filter.sharedMesh != null)
                {
                    mesh = filter.sharedMesh;
                    pre = temp.transform.worldToLocalMatrix * filter.transform.localToWorldMatrix;
                }
            }

            Object.Destroy(temp);
            return mesh != null ? new PropMesh(mesh, pre) : null;
        }
    }
}
