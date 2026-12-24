using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CityMesh
    {
        private const float FlatWall = 1f;

        public List<CityVertex> Vertices { get; } = new List<CityVertex>();
        public List<int> Indices { get; } = new List<int>();
        public float Stamp { get; set; }
        public float Base { get; set; }
        public float Along { get; set; }
        public Color32 Color { get; set; }
        public CitySkin Skin { get; set; }

        public static Vector3 Raise(Vector2 spot, float height) => new Vector3(spot.x, height, spot.y);

        public static Color32 Shade(Color32 color, float amount)
        {
            return new Color32(Scale(color.r, amount), Scale(color.g, amount), Scale(color.b, amount), 0);
        }

        public void Triangle(Vector3 first, Vector3 second, Vector3 third)
        {
            Color32 normal = NormalOf(first, second, third);
            int start = Vertices.Count;
            Add(first, normal, new Vector2(0f, FlatWall));
            Add(second, normal, new Vector2(0f, FlatWall));
            Add(third, normal, new Vector2(0f, FlatWall));
            Link(start, 1, 2);
        }

        public void Quad(Vector3 first, Vector3 second, Vector3 third, Vector3 fourth)
        {
            Color32 normal = NormalOf(first, second, third);
            var wall = new Vector2(0f, FlatWall);
            int start = Vertices.Count;
            Add(first, normal, wall);
            Add(second, normal, wall);
            Add(third, normal, wall);
            Add(fourth, normal, wall);
            Link(start, 1, 2);
            Link(start, 2, 3);
        }

        public void Wall(Vector3 first, Vector3 second, Vector3 third, Vector3 fourth)
        {
            float next = Along + new Vector2(second.x - first.x, second.z - first.z).magnitude;
            Color32 normal = NormalOf(first, second, third);
            int start = Vertices.Count;
            Add(first, normal, new Vector2(Along, first.y - Base));
            Add(second, normal, new Vector2(next, second.y - Base));
            Add(third, normal, new Vector2(next, third.y - Base));
            Add(fourth, normal, new Vector2(Along, fourth.y - Base));
            Link(start, 1, 2);
            Link(start, 2, 3);
        }

        public void Fan(Vector2[] outline, float height)
        {
            for (int index = 1; index < outline.Length - 1; index++)
            {
                Triangle(Raise(outline[0], height), Raise(outline[index], height), Raise(outline[index + 1], height));
            }
        }

        private void Link(int start, int second, int third)
        {
            Indices.Add(start);
            Indices.Add(start + third);
            Indices.Add(start + second);
        }

        private void Add(Vector3 position, Color32 normal, Vector2 wall)
        {
            Color32 color = Color;
            color.a = (byte)Skin;
            Vertices.Add(
                new CityVertex
                {
                    Position = position,
                    Normal = normal,
                    Color = color,
                    Wall = wall,
                    Growth = new Vector2(Stamp, Base),
                }
            );
        }

        private static Color32 NormalOf(Vector3 first, Vector3 second, Vector3 third)
        {
            Vector3 normal = Vector3.Cross(third - first, second - first).normalized;
            return new Color32(Encode(normal.x), Encode(normal.y), Encode(normal.z), byte.MaxValue);
        }

        private static byte Encode(float part) => (byte)Mathf.RoundToInt((part + 1f) * 0.5f * byte.MaxValue);

        private static byte Scale(byte part, float amount) => (byte)Mathf.Clamp(part * amount, 0f, byte.MaxValue);
    }
}
