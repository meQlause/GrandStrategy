using System;
using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class ContourTracer
    {
        private const int Smoothing = 4;
        private const float MinLength = 0.12f;

        private static readonly int[] Edges =
        {
            -1, -1, -1, -1,
            3, 0, -1, -1,
            0, 1, -1, -1,
            3, 1, -1, -1,
            1, 2, -1, -1,
            3, 0, 1, 2,
            0, 2, -1, -1,
            3, 2, -1, -1,
            3, 2, -1, -1,
            0, 2, -1, -1,
            0, 1, 3, 2,
            1, 2, -1, -1,
            3, 1, -1, -1,
            0, 1, -1, -1,
            3, 0, -1, -1,
            -1, -1, -1, -1,
        };

        private readonly Dictionary<int, int> _nodes = new Dictionary<int, int>();
        private readonly List<Vector2> _points = new List<Vector2>();
        private readonly List<(int First, int Second)> _links = new List<(int First, int Second)>();
        private readonly List<bool> _isUsed = new List<bool>();
        private readonly Stack<WarLine> _spare = new Stack<WarLine>();
        private FrontWindow _window;
        private float _level;

        public void Trace(FrontWindow window, float level, List<WarLine> lines)
        {
            Recycle(lines);
            _window = window;
            _level = level;
            _nodes.Clear();
            _points.Clear();
            _links.Clear();
            _isUsed.Clear();
            for (int row = 0; row < window.Rows - 1; row++)
            {
                for (int col = 0; col < window.Cols - 1; col++)
                {
                    March(row * window.Cols + col);
                }
            }

            Collect(lines, true);
            Collect(lines, false);
            lines.Sort((first, second) => second.Length.CompareTo(first.Length));
        }

        public void Recycle(List<WarLine> lines)
        {
            foreach (WarLine line in lines)
            {
                line.Clear();
                _spare.Push(line);
            }

            lines.Clear();
        }

        private void March(int slot)
        {
            int above = slot + _window.Cols;
            if (!IsLandPair(slot) || !IsLandPair(above))
            {
                return;
            }

            int shape = (IsAbove(slot) ? 1 : 0) | (IsAbove(slot + 1) ? 2 : 0);
            shape |= (IsAbove(above + 1) ? 4 : 0) | (IsAbove(above) ? 8 : 0);
            for (int pair = 0; pair < 4; pair += 2)
            {
                int first = Edges[shape * 4 + pair];
                if (first >= 0)
                {
                    Link(Node(slot, first), Node(slot, Edges[shape * 4 + pair + 1]));
                }
            }
        }

        private bool IsLandPair(int slot) => _window.IsLand(slot) && _window.IsLand(slot + 1);

        private bool IsAbove(int slot) => _window.Value(slot) > _level;

        private int Node(int slot, int edge)
        {
            int from = edge == 1 ? slot + 1 : edge == 2 ? slot + _window.Cols : slot;
            bool isUpright = edge == 1 || edge == 3;
            int key = from * 2 + (isUpright ? 1 : 0);
            if (_nodes.TryGetValue(key, out int node))
            {
                return node;
            }

            int until = isUpright ? from + _window.Cols : from + 1;
            float low = _window.Value(from);
            float span = _window.Value(until) - low;
            float mix = Mathf.Abs(span) > 0.000001f ? Mathf.Clamp01((_level - low) / span) : 0.5f;
            _nodes[key] = _points.Count;
            _points.Add(Vector2.Lerp(_window.Center(from), _window.Center(until), mix));
            _links.Add((-1, -1));
            _isUsed.Add(false);
            return _points.Count - 1;
        }

        private void Link(int first, int second)
        {
            if (first != second)
            {
                Attach(first, second);
                Attach(second, first);
            }
        }

        private void Attach(int node, int other)
        {
            (int First, int Second) link = _links[node];
            _links[node] = link.First < 0 ? (other, link.Second) : (link.First, other);
        }

        private void Collect(List<WarLine> lines, bool isEndOnly)
        {
            for (int node = 0; node < _points.Count; node++)
            {
                bool isEnd = _links[node].Second < 0;
                if (_isUsed[node] || (isEndOnly && !isEnd))
                {
                    continue;
                }

                WarLine line = _spare.Count > 0 ? _spare.Pop() : new WarLine();
                Walk(node, line);
                Keep(line, lines);
            }
        }

        private void Walk(int start, WarLine line)
        {
            int node = start;
            while (node >= 0 && !_isUsed[node])
            {
                _isUsed[node] = true;
                line.Add(_points[node]);
                (int first, int second) = _links[node];
                node = first >= 0 && !_isUsed[first] ? first : second;
            }
        }

        private void Keep(WarLine line, List<WarLine> lines)
        {
            line.Finish(Math.Min(Smoothing, line.Count / 3));
            if (line.Count > 2 && line.Length > MinLength)
            {
                lines.Add(line);
                return;
            }

            line.Clear();
            _spare.Push(line);
        }
    }
}
