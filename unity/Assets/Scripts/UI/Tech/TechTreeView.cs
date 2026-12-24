using System;
using System.Collections.Generic;
using System.Linq;
using GS.Research;
using GS.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class TechTreeView
    {
        private const float PickedEdge = 3f;
        private const float GoalSize = 16f;

        private readonly SectionContext _context;
        private readonly TechWindowState _state;
        private readonly RectTransform _view;
        private readonly RectTransform _canvas;
        private readonly ScrollRect _scroll;
        private readonly Dictionary<int, Image> _bars = new Dictionary<int, Image>();

        public TechTreeView(RectTransform parent, SectionContext context, TechWindowState state)
        {
            _context = context;
            _state = state;
            _view = UiFactory.Panel(parent, "Tree", new Color(0f, 0f, 0f, 0.01f));
            _view.gameObject.AddComponent<RectMask2D>();
            _canvas = SectionKit.Area(_view, "Canvas", new Vector4(0f, 0f, 0f, 1f), Vector4.zero);
            _canvas.pivot = new Vector2(0f, 0.5f);
            _scroll = _view.gameObject.AddComponent<ScrollRect>();
            _scroll.vertical = false;
            _scroll.horizontal = true;
            _scroll.movementType = ScrollRect.MovementType.Clamped;
            _scroll.viewport = _view;
            _scroll.content = _canvas;
        }

        public RectTransform Root => _view;

        public Action<int> Picked { get; set; }

        private TechBoard Board => _context.Sim.Tech;

        public void Build()
        {
            _bars.Clear();
            foreach (Transform child in _canvas)
            {
                UnityEngine.Object.Destroy(child.gameObject);
            }

            TechTree tree = Board.Tree;
            var layout = new TechLayout(tree, _state.Branch, _view.rect.height / UiMetrics.Scale);
            _canvas.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, UiMetrics.Units(layout.Width));
            var links = new TechLinks(_canvas, layout, Board.State(_context.Player));
            foreach (int index in layout.Nodes)
            {
                links.Add(tree.Nodes[index]);
            }

            for (int lane = 0; lane < tree.Branches[_state.Branch].Lanes.Count; lane++)
            {
                Label(tree.Branches[_state.Branch].Lanes[lane].Name, layout.LaneTop(lane));
            }

            IReadOnlyCollection<int> chain = Board.GoalChain(_context.Player);
            foreach (int index in layout.Nodes)
            {
                Node(tree, tree.Nodes[index], layout.Corner(index));
                if (chain.Contains(index))
                {
                    Step(layout.Corner(index), index == Board.State(_context.Player).Goal);
                }
            }
        }

        public void Tick()
        {
            foreach (KeyValuePair<int, Image> bar in _bars)
            {
                TechNodeTile.Share(bar.Value, (float)Board.Progress(_context.Player, bar.Key));
            }
        }

        public void LookAt(int index)
        {
            if (index < 0)
            {
                return;
            }

            float height = _view.rect.height / UiMetrics.Scale;
            var layout = new TechLayout(Board.Tree, _state.Branch, height);
            float view = _view.rect.width;
            float room = UiMetrics.Units(layout.Width) - view;
            float middle = UiMetrics.Units(layout.Corner(index).x + (TechLayout.NodeWidth / 2f)) - (view / 2f);
            _scroll.StopMovement();
            _scroll.horizontalNormalizedPosition = room > 0f ? Mathf.Clamp01(middle / room) : 0f;
        }

        public int Current()
        {
            int active = Board.State(_context.Player).Target(_state.Branch);
            return active >= 0 ? active : Board.Tree.InBranch(_state.Branch).DefaultIfEmpty(-1).First();
        }

        private void Label(string name, float top)
        {
            RectTransform area = SectionKit.Area(
                _canvas,
                "Lane",
                new Vector4(0f, 1f, 0f, 1f),
                new Vector4(8f, -top - TechLayout.LabelHeight, 260f, -top)
            );
            Text label = SectionKit.Write(area, name, 12.5f);
            label.font = UiFactory.FontOf(UiFontRole.Label);
            label.color = UiPalette.Muted;
            area.gameObject.AddComponent<TechLaneLabel>().Follow(_canvas);
        }

        private void Node(TechTree tree, TechNode node, Vector2 corner)
        {
            TechStatus status = Board.Status(_context.Player, node.Index);
            if (node.Index == _state.Picked)
            {
                Outline(corner);
            }

            RectTransform tile = TechNodeTile.Frame(_canvas, corner, status);
            TechNodeTile.Fill(tile, tree, node, status);
            if (status == TechStatus.Active)
            {
                Image bar = TechNodeTile.Bar(tile);
                TechNodeTile.Share(bar, (float)Board.Progress(_context.Player, node.Index));
                _bars[node.Index] = bar;
            }

            if (status != TechStatus.Fogged)
            {
                TechNodeTile.Press(tile, "Tech_" + node.TechId, () => Picked?.Invoke(node.Index));
            }
        }

        private void Step(Vector2 corner, bool isGoal)
        {
            Image mark = LeverArt.Piece(_canvas, isGoal ? "permata_isi" : "permata_kosong");
            float left = corner.x + TechLayout.NodeWidth - (GoalSize / 2f);
            float top = -corner.y + (GoalSize / 2f);
            var place = new Vector4(left, top - GoalSize, left + GoalSize, top);
            UiPlace.Set(mark.rectTransform, new Vector4(0f, 1f, 0f, 1f), place);
        }

        private void Outline(Vector2 corner)
        {
            Image outline = UiFactory.Panel(_canvas, "Picked", UiPalette.BronzeLight).GetComponent<Image>();
            outline.raycastTarget = false;
            var box = new Vector4(
                corner.x - PickedEdge,
                -corner.y - TechLayout.NodeHeight - PickedEdge,
                corner.x + TechLayout.NodeWidth + PickedEdge,
                -corner.y + PickedEdge
            );
            UiPlace.Set(outline.rectTransform, new Vector4(0f, 1f, 0f, 1f), box);
        }
    }
}
