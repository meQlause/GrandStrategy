using UnityEngine;

namespace GS.Unity.Map
{
    internal readonly struct PropBody
    {
        public PropBody(PropMesh mesh, Material material)
        {
            Mesh = mesh;
            Material = material;
        }

        public PropMesh Mesh { get; }
        public Material Material { get; }
        public bool IsReady => Mesh != null;
    }
}
