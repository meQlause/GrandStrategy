using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal static class UnitMeshMerger
    {
        public static Mesh Merge(GameObject model, string name)
        {
            var parts = new List<CombineInstance>();
            foreach (MeshFilter filter in model.GetComponentsInChildren<MeshFilter>(true))
            {
                if (filter.sharedMesh != null)
                {
                    parts.Add(
                        new CombineInstance
                        {
                            mesh = filter.sharedMesh,
                            transform = filter.transform.localToWorldMatrix,
                        }
                    );
                }
            }

            var merged = new Mesh { name = name };
            merged.CombineMeshes(parts.ToArray(), true, true);
            merged.RecalculateBounds();
            return merged;
        }
    }
}
