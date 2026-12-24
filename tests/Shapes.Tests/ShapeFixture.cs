using System.IO;
using System.Linq;
using System.Numerics;
using GS.Shapes;

namespace GS.Tests.Shapes
{
    internal static class ShapeFixture
    {
        public static string Folder(string name)
        {
            string? place = TestFolder();
            while (place != null && !Directory.Exists(Path.Combine(place, "unity")))
            {
                place = Path.GetDirectoryName(place);
            }

            return Path.Combine(place ?? ".", "unity", "Assets", "Resources", "Map", name);
        }

        public static ShapeCatalog Catalog()
        {
            var catalog = new ShapeCatalog();
            foreach (string file in Directory.GetFiles(Folder("Shapes"), "*.json"))
            {
                catalog.Add(File.ReadAllText(file));
            }

            return catalog;
        }

        public static ShapeCatalog Small(string json)
        {
            var catalog = new ShapeCatalog();
            catalog.Add(json);
            return catalog;
        }

        public static ForgeBook Forge() => ForgeBook.Load(File.ReadAllText(Folder("forge.json")));

        public static float Volume(ShapeMesh mesh)
        {
            float volume = 0f;
            for (int index = 0; index < mesh.Triangles.Count; index += 3)
            {
                Vector3 first = mesh.Vertices[mesh.Triangles[index]].Position;
                Vector3 second = mesh.Vertices[mesh.Triangles[index + 1]].Position;
                Vector3 third = mesh.Vertices[mesh.Triangles[index + 2]].Position;
                volume += Vector3.Dot(first, Vector3.Cross(second, third)) / 6f;
            }

            return volume;
        }

        public static float Reach(ShapeMesh mesh) =>
            mesh.Vertices.Max(item => item.Position.X) - mesh.Vertices.Min(item => item.Position.X);

        private static string TestFolder() => NUnit.Framework.TestContext.CurrentContext.TestDirectory;
    }
}
