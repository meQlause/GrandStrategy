using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class ChimneyFinder
    {
        private const int MaxAnchors = 4;
        private const float ClusterShare = 0.12f;

        private readonly Dictionary<PropMesh, List<Vector3>> _cache = new Dictionary<PropMesh, List<Vector3>>();

        public List<Vector3> Find(PropMesh mesh, float topShare)
        {
            if (
                mesh.Skin is ForgeSkin skin
                && skin.Model.TrySettled(out PropMesh body, out IReadOnlyList<Vector3> peaks)
            )
            {
                return Pick(body, peaks, topShare);
            }

            if (_cache.TryGetValue(mesh, out List<Vector3> found))
            {
                return found;
            }

            found = new List<Vector3>();
            if (mesh.Mesh.isReadable)
            {
                Collect(mesh, topShare, found);
            }

            _cache[mesh] = found;
            return found;
        }

        private static List<Vector3> Pick(PropMesh body, IReadOnlyList<Vector3> peaks, float topShare)
        {
            var found = new List<Vector3>();
            float floor = Mathf.Lerp(body.Bounds.min.y, body.Bounds.max.y, topShare);
            foreach (Vector3 peak in peaks)
            {
                Vector3 point = body.Pre.MultiplyPoint3x4(peak);
                if (point.y >= floor && found.Count < MaxAnchors)
                {
                    found.Add(point);
                }
            }

            return found;
        }

        private static void Collect(PropMesh mesh, float topShare, List<Vector3> output)
        {
            float top = mesh.Bounds.max.y;
            float floor = top - (top - mesh.Bounds.min.y) * (1f - topShare);
            float gap = Mathf.Max(mesh.Bounds.size.x, mesh.Bounds.size.z) * ClusterShare;
            foreach (Vector3 vertex in mesh.Mesh.vertices)
            {
                Vector3 point = mesh.Pre.MultiplyPoint3x4(vertex);
                if (point.y >= floor && output.Count < MaxAnchors && IsApart(output, point, gap))
                {
                    output.Add(new Vector3(point.x, top, point.z));
                }
            }
        }

        private static bool IsApart(List<Vector3> anchors, Vector3 point, float gap)
        {
            foreach (Vector3 anchor in anchors)
            {
                float deltaX = anchor.x - point.x;
                float deltaZ = anchor.z - point.z;
                if (deltaX * deltaX + deltaZ * deltaZ < gap * gap)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
