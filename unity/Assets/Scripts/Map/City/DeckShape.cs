using System;
using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class DeckShape
    {
        private readonly float _width;
        private readonly float _depth;

        public DeckShape(float width, float depth)
        {
            _width = width;
            _depth = depth;
        }

        public float Offset { get; set; }
        public Color32 Top { get; set; }
        public Color32 Side { get; set; }

        public void Lay(CityMesh mesh, IReadOnlyList<Vector2> line, Func<int, float> height)
        {
            mesh.Skin = CitySkin.Plain;
            for (int index = 1; index < line.Count; index++)
            {
                Vector3 nearLeft = Edge(line, index - 1, -1f, height(index - 1));
                Vector3 nearRight = Edge(line, index - 1, 1f, height(index - 1));
                Vector3 farLeft = Edge(line, index, -1f, height(index));
                Vector3 farRight = Edge(line, index, 1f, height(index));
                Vector3 drop = Vector3.down * _depth;
                mesh.Color = Top;
                mesh.Quad(nearLeft, farLeft, farRight, nearRight);
                mesh.Color = Side;
                mesh.Quad(nearLeft + drop, farLeft + drop, farLeft, nearLeft);
                mesh.Quad(farRight + drop, nearRight + drop, nearRight, farRight);
            }
        }

        private Vector3 Edge(IReadOnlyList<Vector2> line, int index, float hand, float height)
        {
            Vector2 side = CityLine.Side(CityLine.HeadingAt(line, index));
            return CityMesh.Raise(line[index] + (side * (Offset + (hand * _width * 0.5f))), height);
        }
    }
}
