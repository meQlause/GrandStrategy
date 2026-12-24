using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal static class CityForms
    {
        private const int CrownSides = 5;
        private const int ConeSides = 4;

        public static Vector2[] Rect(Vector2 spot, Vector2 axis, Vector2 half)
        {
            Vector2 along = axis * half.x;
            Vector2 across = CityLine.Side(axis) * half.y;
            return new[]
            {
                spot - along - across,
                spot + along - across,
                spot + along + across,
                spot - along + across,
            };
        }

        public static Vector2[] Cut(Vector2 spot, Vector2 axis, Vector2 half, float share)
        {
            float edge = Mathf.Min(half.x, half.y) * share;
            Vector2 side = CityLine.Side(axis);
            Vector2 Place(float along, float across) => spot + (axis * along) + (side * across);
            return new[]
            {
                Place(edge - half.x, -half.y),
                Place(half.x - edge, -half.y),
                Place(half.x, edge - half.y),
                Place(half.x, half.y - edge),
                Place(half.x - edge, half.y),
                Place(edge - half.x, half.y),
                Place(-half.x, half.y - edge),
                Place(-half.x, edge - half.y),
            };
        }

        public static Vector2[] Round(Vector2 spot, Vector2 axis, float radius, int sides)
        {
            var outline = new Vector2[sides];
            float start = Mathf.Atan2(axis.y, axis.x);
            for (int side = 0; side < sides; side++)
            {
                outline[side] = spot + (CityLine.Turn(start + (side * 2f * Mathf.PI / sides)) * radius);
            }

            return outline;
        }

        public static void Extrude(CityMesh mesh, Vector2[] outline, Vector2[] top, Vector2 span)
        {
            mesh.Along = 0f;
            for (int side = 0; side < outline.Length; side++)
            {
                int next = (side + 1) % outline.Length;
                mesh.Wall(
                    CityMesh.Raise(outline[side], span.x),
                    CityMesh.Raise(outline[next], span.x),
                    CityMesh.Raise(top[next], span.y),
                    CityMesh.Raise(top[side], span.y)
                );
                mesh.Along += (outline[next] - outline[side]).magnitude;
            }
        }

        public static void Hip(CityMesh mesh, Vector2[] eaves, Vector2 span, float ridge)
        {
            Vector2 middle = (eaves[0] + eaves[2]) * 0.5f;
            Vector2 half = (eaves[1] - eaves[0]) * (0.5f * ridge);
            Vector3 start = CityMesh.Raise(middle - half, span.y);
            Vector3 end = CityMesh.Raise(middle + half, span.y);
            Vector3 Corner(int index) => CityMesh.Raise(eaves[index], span.x);
            mesh.Quad(Corner(0), Corner(1), end, start);
            mesh.Quad(Corner(2), Corner(3), start, end);
            mesh.Triangle(Corner(1), Corner(2), end);
            mesh.Triangle(Corner(3), Corner(0), start);
        }

        public static void Tree(CityMesh mesh, Vector3 root, Vector2 size, Color32 color)
        {
            var spot = new Vector2(root.x, root.z);
            float turn = CityHash.At(spot, CrownSides) * Mathf.PI;
            Vector2[] low = Round(spot, CityLine.Turn(turn), size.x * 0.62f, CrownSides);
            Vector2[] middle = Round(spot, CityLine.Turn(turn), size.x, CrownSides);
            Vector2[] high = Round(spot, CityLine.Turn(turn), size.x * 0.55f, CrownSides);
            Vector3 peak = root + new Vector3(0f, size.y, 0f);
            mesh.Skin = CitySkin.Plain;
            for (int side = 0; side < CrownSides; side++)
            {
                int next = (side + 1) % CrownSides;
                float light = 0.8f + (0.05f * (side * 2 % CrownSides));
                mesh.Color = CityMesh.Shade(color, light * 0.72f);
                Belt(mesh, low, middle, new Vector3(root.y, root.y + (size.y * 0.5f), side));
                mesh.Color = CityMesh.Shade(color, light);
                Belt(mesh, middle, high, new Vector3(root.y + (size.y * 0.5f), root.y + (size.y * 0.92f), side));
                mesh.Color = CityMesh.Shade(color, 1.08f);
                float crown = root.y + (size.y * 0.92f);
                mesh.Triangle(CityMesh.Raise(high[side], crown), CityMesh.Raise(high[next], crown), peak);
            }
        }

        public static void Cone(CityMesh mesh, Vector3 root, Vector2 size, Color32 color)
        {
            Vector2[] skirt = Round(new Vector2(root.x, root.z), Vector2.right, size.x, ConeSides);
            Vector3 peak = root + new Vector3(0f, size.y, 0f);
            mesh.Skin = CitySkin.Plain;
            for (int side = 0; side < ConeSides; side++)
            {
                mesh.Color = CityMesh.Shade(color, 0.8f + (0.08f * side));
                Vector3 first = CityMesh.Raise(skirt[side], root.y);
                mesh.Triangle(first, CityMesh.Raise(skirt[(side + 1) % ConeSides], root.y), peak);
            }
        }

        public static void Ribbon(CityMesh mesh, IReadOnlyList<Vector2> line, RibbonShape shape)
        {
            for (int index = 1; index < line.Count; index++)
            {
                Vector2 before = CityLine.Side(CityLine.HeadingAt(line, index - 1));
                Vector2 after = CityLine.Side(CityLine.HeadingAt(line, index));
                mesh.Quad(
                    shape.Edge(line[index - 1], before, -1f),
                    shape.Edge(line[index], after, -1f),
                    shape.Edge(line[index], after, 1f),
                    shape.Edge(line[index - 1], before, 1f)
                );
            }
        }

        private static void Belt(CityMesh mesh, Vector2[] low, Vector2[] high, Vector3 span)
        {
            int side = (int)span.z;
            int next = (side + 1) % low.Length;
            mesh.Quad(
                CityMesh.Raise(low[side], span.x),
                CityMesh.Raise(low[next], span.x),
                CityMesh.Raise(high[next], span.y),
                CityMesh.Raise(high[side], span.y)
            );
        }
    }

    internal sealed class RibbonShape
    {
        private readonly ICityGround _ground;

        public RibbonShape(ICityGround ground)
        {
            _ground = ground;
        }

        public float Width { get; set; }
        public float Offset { get; set; }
        public float Lift { get; set; }

        public Vector3 Edge(Vector2 spot, Vector2 side, float hand)
        {
            Vector2 place = spot + (side * (Offset + (hand * Width * 0.5f)));
            return CityMesh.Raise(place, Mathf.Max(0f, _ground.HeightAt(place)) + Lift);
        }
    }
}
