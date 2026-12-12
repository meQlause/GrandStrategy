using UnityEngine;

namespace GS.Unity.Map
{
    public static class DecalGrid
    {
        public static Mesh Create(float halfSize, int cells)
        {
            int side = cells + 1;
            var vertices = new Vector3[side * side];
            for (int row = 0; row < side; row++)
            {
                for (int col = 0; col < side; col++)
                {
                    float x = (col / (float)cells * 2f - 1f) * halfSize;
                    float z = (row / (float)cells * 2f - 1f) * halfSize;
                    vertices[row * side + col] = new Vector3(x, 0f, z);
                }
            }

            var mesh = new Mesh { vertices = vertices, triangles = Triangles(cells) };
            mesh.bounds = new Bounds(Vector3.zero, new Vector3(halfSize * 2f, 4f, halfSize * 2f));
            return mesh;
        }

        public static GameObject Spawn(string name, Transform parent, Mesh mesh, Material material)
        {
            var decal = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            decal.transform.SetParent(parent, false);
            decal.GetComponent<MeshFilter>().sharedMesh = mesh;
            MeshRenderer renderer = decal.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            decal.SetActive(false);
            return decal;
        }

        private static int[] Triangles(int cells)
        {
            int side = cells + 1;
            var triangles = new int[cells * cells * 6];
            int cursor = 0;
            for (int row = 0; row < cells; row++)
            {
                for (int col = 0; col < cells; col++)
                {
                    int first = row * side + col;
                    triangles[cursor++] = first;
                    triangles[cursor++] = first + side;
                    triangles[cursor++] = first + 1;
                    triangles[cursor++] = first + 1;
                    triangles[cursor++] = first + side;
                    triangles[cursor++] = first + side + 1;
                }
            }

            return triangles;
        }
    }
}
