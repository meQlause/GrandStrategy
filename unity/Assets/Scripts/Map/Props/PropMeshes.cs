using System.Collections.Generic;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class PropMeshes
    {
        private const string Folder = "Models/PropKit/";

        private readonly Dictionary<string, PropMesh> _cache = new Dictionary<string, PropMesh>();

        private readonly Dictionary<(PropMesh, ForgeModel), PropMesh> _forged =
            new Dictionary<(PropMesh, ForgeModel), PropMesh>();
        private readonly CivilLibrary _civil;
        private readonly ForgeWorkshop _workshop;

        public PropMeshes(CivilLibrary civil, ForgeWorkshop workshop)
        {
            _workshop = workshop;
            _civil = civil;
        }

        public PropMesh Get(string model)
        {
            if (string.IsNullOrEmpty(model))
            {
                return null;
            }

            if (!_cache.TryGetValue(model, out PropMesh found))
            {
                found = _civil.Load(model) ?? Load(model);
                _cache[model] = found;
            }

            return found;
        }

        public PropMesh Get(string model, CountrySnapshot snapshot)
        {
            PropMesh plain = Get(model);
            return plain != null ? Dress(plain, _workshop.Find(model, snapshot)) : null;
        }

        public PropMesh GetAt(string model, float age)
        {
            PropMesh plain = Get(model);
            return plain != null ? Dress(plain, _workshop.FindAt(model, age)) : null;
        }

        private PropMesh Dress(PropMesh plain, ForgeModel model)
        {
            if (model == null || model.IsFailed)
            {
                return plain;
            }

            var key = (plain, model);
            if (!_forged.TryGetValue(key, out PropMesh found))
            {
                found = new PropMesh(plain.Mesh, plain.Pre, new ForgeSkin(model, plain, _workshop));
                _forged[key] = found;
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
