using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GS.Unity.Map
{
    internal static class ScatterMesh
    {
        private const float GroundReach = 2f;

        public static Mesh Build(PropMesh source, IReadOnlyList<ScatterSpot> spots, string name)
        {
            var pieces = new CombineInstance[spots.Count];
            var anchors = new List<Vector3>();
            for (int index = 0; index < spots.Count; index++)
            {
                ScatterSpot spot = spots[index];
                var position = new Vector3(spot.Center.x, 0f, spot.Center.y);
                Matrix4x4 place = Matrix4x4.TRS(position, Quaternion.Euler(0f, spot.Yaw, 0f), Vector3.one);
                pieces[index].mesh = source.Mesh;
                pieces[index].transform = place * source.Pre;
                var anchor = new Vector3(spot.Threshold, spot.Center.x, spot.Center.y);
                for (int vertex = 0; vertex < source.Mesh.vertexCount; vertex++)
                {
                    anchors.Add(anchor);
                }
            }

            var mesh = new Mesh { name = name, indexFormat = IndexFormat.UInt32 };
            mesh.CombineMeshes(pieces, true, true);
            mesh.SetUVs(1, anchors);
            Bounds bounds = mesh.bounds;
            bounds.Expand(new Vector3(0f, GroundReach, 0f));
            mesh.bounds = bounds;
            return mesh;
        }
    }
}
