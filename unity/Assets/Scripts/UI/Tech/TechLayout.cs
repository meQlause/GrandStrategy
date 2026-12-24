using System;
using System.Collections.Generic;
using System.Linq;
using GS.Research;
using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class TechLayout
    {
        public const float NodeWidth = 138f;
        public const float NodeHeight = 38f;
        public const float LabelHeight = 15f;

        private const float ColumnStep = 162f;
        private const float Margin = 8f;
        private const float WidestRow = 130f;
        private const float PhoneRow = 66f;
        private const int Slack = 2;

        private readonly Dictionary<int, Vector2Int> _cells = new Dictionary<int, Vector2Int>();
        private readonly float _row;

        public TechLayout(TechTree tree, int branch, float height)
        {
            int lanes = tree.Branches[branch].Lanes.Count;
            _row = Mathf.Min(UiMetrics.IsWide ? WidestRow : PhoneRow, height / lanes);
            var ends = new int[lanes];
            int front = 0;
            foreach (TechNode node in tree.InBranch(branch).Select(index => tree.Nodes[index]))
            {
                int column = Math.Max(ends[node.Lane], front - Slack);
                foreach (int need in node.Needs.SelectMany(group => group))
                {
                    column = _cells.TryGetValue(need, out Vector2Int cell) ? Math.Max(column, cell.x + 1) : column;
                }

                _cells[node.Index] = new Vector2Int(column, node.Lane);
                ends[node.Lane] = column + 1;
                front = Math.Max(front, column);
            }

            Width = ((front + 1) * ColumnStep) + Margin;
        }

        public float Width { get; }

        public IEnumerable<int> Nodes => _cells.Keys;

        public bool Has(int index) => _cells.ContainsKey(index);

        public Vector2 Corner(int index)
        {
            Vector2Int cell = _cells[index];
            return new Vector2(Margin + (cell.x * ColumnStep), LaneTop(cell.y) + LabelHeight);
        }

        public float LaneTop(int lane) => (lane * _row) + ((_row - NodeHeight - LabelHeight) / 2f);
    }
}
