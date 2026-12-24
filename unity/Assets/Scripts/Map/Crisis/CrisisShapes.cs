using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CrisisShapes
    {
        private const int DiscSides = 20;
        private const int BallSides = 7;
        private const int BallRings = 4;
        private const int SheetSteps = 6;
        private const float KindScale = 255f;

        private readonly List<Vector3> _positions = new List<Vector3>();
        private readonly List<Vector3> _normals = new List<Vector3>();
        private readonly List<Color> _colors = new List<Color>();
        private readonly List<Vector2> _cloth = new List<Vector2>();
        private readonly List<int> _triangles = new List<int>();
        private Matrix4x4 _place;
        private Color _color;
        private CrisisPieceConfig _piece;

        public void Add(CrisisPieceConfig piece)
        {
            _piece = piece;
            _place = Matrix4x4.TRS(piece.spot, Quaternion.Euler(0f, piece.yaw, piece.tilt), piece.size);
            ColorUtility.TryParseHtmlString(piece.color, out _color);
            _color.a = piece.kind / KindScale;
            switch (piece.shape)
            {
                case "ball":
                    Ball();
                    break;
                case "disc":
                    Disc();
                    break;
                case "roof":
                    Roof();
                    break;
                case "sheet":
                    Sheet();
                    break;
                case "cross":
                    Box(new Vector3(1f, 1f, 0.32f), Vector2.one);
                    Box(new Vector3(0.32f, 1f, 1f), Vector2.one);
                    break;
                default:
                    Box(Vector3.one, piece.top);
                    break;
            }
        }

        public Mesh Build(string name)
        {
            var mesh = new Mesh { name = "Crisis_" + name };
            mesh.SetVertices(_positions);
            mesh.SetNormals(_normals);
            mesh.SetColors(_colors);
            mesh.SetUVs(0, _cloth);
            mesh.SetTriangles(_triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        private void Box(Vector3 size, Vector2 top)
        {
            Vector3 low = new Vector3(size.x, 0f, size.z) * 0.5f;
            Vector3 high = new Vector3(low.x * top.x, size.y, low.z * top.y);
            Side(new Vector3(-low.x, 0f, low.z), new Vector3(low.x, 0f, low.z), high, Vector3.one);
            Side(new Vector3(low.x, 0f, -low.z), new Vector3(-low.x, 0f, -low.z), high, new Vector3(1f, 1f, -1f));
            Quad(
                new Vector3(low.x, 0f, low.z),
                new Vector3(low.x, 0f, -low.z),
                new Vector3(high.x, high.y, high.z),
                new Vector3(high.x, high.y, -high.z)
            );
            Quad(
                new Vector3(-low.x, 0f, -low.z),
                new Vector3(-low.x, 0f, low.z),
                new Vector3(-high.x, high.y, -high.z),
                new Vector3(-high.x, high.y, high.z)
            );
            Quad(
                new Vector3(-high.x, high.y, high.z),
                new Vector3(high.x, high.y, high.z),
                new Vector3(-high.x, high.y, -high.z),
                new Vector3(high.x, high.y, -high.z)
            );
        }

        private void Side(Vector3 left, Vector3 right, Vector3 high, Vector3 facing)
        {
            float depth = high.z * facing.z;
            Quad(
                left,
                right,
                new Vector3(high.x * Mathf.Sign(left.x), high.y, depth),
                new Vector3(high.x * Mathf.Sign(right.x), high.y, depth)
            );
        }

        private void Roof()
        {
            var ridge = new Vector3(0.5f, 1f, 0f);
            var back = new Vector3(-0.5f, 1f, 0f);
            Quad(new Vector3(-0.5f, 0f, 0.5f), new Vector3(0.5f, 0f, 0.5f), back, ridge);
            Quad(new Vector3(0.5f, 0f, -0.5f), new Vector3(-0.5f, 0f, -0.5f), ridge, back);
            Triangle(new Vector3(0.5f, 0f, 0.5f), new Vector3(0.5f, 0f, -0.5f), ridge);
            Triangle(new Vector3(-0.5f, 0f, -0.5f), new Vector3(-0.5f, 0f, 0.5f), back);
        }

        private void Disc()
        {
            Vector2 top = _piece.top * 0.5f;
            for (int side = 0; side < DiscSides; side++)
            {
                Vector3 from = Around(side, DiscSides);
                Vector3 until = Around(side + 1, DiscSides);
                Vector3 highFrom = new Vector3(from.x * top.x, 1f, from.z * top.y);
                Vector3 highUntil = new Vector3(until.x * top.x, 1f, until.z * top.y);
                Quad(until * 0.5f, from * 0.5f, highUntil, highFrom);
                Triangle(highUntil, highFrom, Vector3.up);
            }
        }

        private void Ball()
        {
            for (int ring = 0; ring < BallRings; ring++)
            {
                for (int side = 0; side < BallSides; side++)
                {
                    Quad(
                        Globe(side + 1, ring),
                        Globe(side, ring),
                        Globe(side + 1, ring + 1),
                        Globe(side, ring + 1)
                    );
                }
            }
        }

        private void Sheet()
        {
            for (int step = 0; step < SheetSteps; step++)
            {
                float from = step / (float)SheetSteps;
                float until = (step + 1f) / SheetSteps;
                Quad(new Vector3(from, 0f), new Vector3(until, 0f), new Vector3(from, 1f), new Vector3(until, 1f));
                Quad(new Vector3(until, 0f), new Vector3(from, 0f), new Vector3(until, 1f), new Vector3(from, 1f));
            }
        }

        private static Vector3 Around(int side, int sides)
        {
            float angle = side * Mathf.PI * 2f / sides;
            return new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
        }

        private static Vector3 Globe(int side, int ring)
        {
            float rise = ring * Mathf.PI / BallRings;
            return Around(side, BallSides) * (Mathf.Sin(rise) * 0.5f) + Vector3.up * (0.5f - Mathf.Cos(rise) * 0.5f);
        }

        private void Triangle(Vector3 first, Vector3 second, Vector3 third)
        {
            Vector3 normal = NormalOf(first, second, third);
            int start = _positions.Count;
            Put(first, normal);
            Put(second, normal);
            Put(third, normal);
            _triangles.Add(start);
            _triangles.Add(start + 1);
            _triangles.Add(start + 2);
        }

        private void Quad(Vector3 left, Vector3 right, Vector3 highLeft, Vector3 highRight)
        {
            Triangle(left, right, highRight);
            Triangle(left, highRight, highLeft);
        }

        private Vector3 NormalOf(Vector3 first, Vector3 second, Vector3 third)
        {
            Vector3 origin = _place.MultiplyPoint3x4(first);
            Vector3 along = _place.MultiplyPoint3x4(second) - origin;
            Vector3 rise = _place.MultiplyPoint3x4(third) - origin;
            return Vector3.Cross(along, rise).normalized;
        }

        private void Put(Vector3 point, Vector3 normal)
        {
            _positions.Add(_place.MultiplyPoint3x4(point));
            _normals.Add(normal);
            _colors.Add(_color);
            _cloth.Add(new Vector2(point.x, point.y));
        }
    }
}
