using System.Collections.Generic;
using GS.Research;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class TechWindow
    {
        private const float HeadHeight = 48f;
        private const float RailWidth = 150f;
        private const float WideRail = 190f;
        private const float DetailWidth = 262f;
        private const float WideDetail = 320f;

        private readonly SectionContext _context;
        private readonly TechWindowState _state = new TechWindowState();
        private readonly RectTransform _root;
        private readonly RectTransform _body;
        private readonly TechWindowHead _head;
        private readonly TechRail _rail;
        private readonly TechTreeView _tree;
        private readonly TechDetail _detail;
        private readonly TechOverview _overview;
        private string _shown = string.Empty;

        public TechWindow(Transform parent, SectionContext context)
        {
            _context = context;
            _root = UiFactory.Panel(parent, "TechWindow", UiPalette.Panel);
            WindowPlace.Whole(_root);
            Fade.Attach(_root);
            UiFrame.AddGloss(_root);
            _head = new TechWindowHead(_root, HeadHeight);
            var inside = new Vector4(9f, 8f, -9f, -HeadHeight - 4f);
            _body = SectionKit.Area(_root, "Body", new Vector4(0f, 0f, 1f, 1f), inside);
            _rail = new TechRail(_body, context);
            _tree = new TechTreeView(_body, context, _state);
            _detail = new TechDetail(_body, context, _state);
            _overview = new TechOverview(_body, context);
            UiFrame.AddBorder(_root);
            UiWindow.Attach(_root, Hide);
            Wire();
            _root.gameObject.SetActive(false);
        }

        public bool IsOpen => _root.gameObject.activeSelf;

        private TechBoard Board => _context.Sim?.Tech;

        public void Open()
        {
            if (Board == null)
            {
                return;
            }

            _root.gameObject.SetActive(true);
            _root.SetAsLastSibling();
            _shown = string.Empty;
            Refresh();
        }

        public void Hide() => _root.gameObject.SetActive(false);

        public void Refresh()
        {
            if (!IsOpen || Board == null)
            {
                return;
            }

            string now = Fingerprint();
            if (now != _shown)
            {
                _shown = now;
                Build();
                return;
            }

            _overview.Tick();
            _tree.Tick();
            _detail.Tick();
        }

        private void Wire()
        {
            _head.Close.onClick.AddListener(Hide);
            _head.All.onClick.AddListener(() => Show(_state.Branch, true));
            _head.Focused = level => Focus(_state.Branch, level);
            _rail.Picked = branch => Show(branch, false);
            _overview.Picked = branch => Show(branch, false);
            _overview.Focused = Focus;
            _tree.Picked = Pick;
            _detail.Changed = Refresh;
            _detail.Jump = Jump;
        }

        private void Show(int branch, bool isOverview)
        {
            _state.Branch = branch;
            _state.IsOverview = isOverview;
            _state.Picked = -1;
            Refresh();
            if (!isOverview)
            {
                _tree.LookAt(_tree.Current());
            }
        }

        private void Pick(int index)
        {
            _state.Picked = _state.Picked == index ? -1 : index;
            Refresh();
            _tree.LookAt(_state.Picked);
            _detail.Rewind();
        }

        private void Jump(int index)
        {
            _state.Branch = Board.Tree.Nodes[index].Branch;
            _state.Picked = -1;
            Pick(index);
        }

        private void Focus(int branch, TechFocus level)
        {
            string id = Board.Tree.Branches[branch].BranchId;
            _context.Sim.Player.SetResearchFocus(_context.Player, id, level);
            Refresh();
        }

        private void Build()
        {
            bool hasDetail = !_state.IsOverview && _state.Picked >= 0;
            _overview.Root.gameObject.SetActive(_state.IsOverview);
            _rail.Root.gameObject.SetActive(!_state.IsOverview);
            _tree.Root.gameObject.SetActive(!_state.IsOverview);
            _detail.Root.gameObject.SetActive(hasDetail);
            _head.Show(Board, _context.Player, _state);
            float rail = UiMetrics.IsWide ? WideRail : RailWidth;
            float side = UiMetrics.IsWide ? WideDetail : DetailWidth;
            UiPlace.Set(_rail.Root, new Vector4(0f, 0f, 0f, 1f), new Vector4(0f, 0f, rail, 0f));
            var middle = new Vector4(rail + 2f, 0f, hasDetail ? -side - 4f : 0f, 0f);
            UiPlace.Set(_tree.Root, new Vector4(0f, 0f, 1f, 1f), middle);
            UiPlace.Set(_detail.Root, new Vector4(1f, 0f, 1f, 1f), new Vector4(-side, 0f, 0f, 2f));
            UiPlace.Set(_overview.Root, new Vector4(0f, 0f, 1f, 1f), new Vector4(4f, 0f, -4f, 0f));
            if (_state.IsOverview)
            {
                _overview.Build();
                return;
            }

            _rail.Build(_state.Branch);
            _tree.Build();
            if (hasDetail)
            {
                _detail.Build();
            }
        }

        private string Fingerprint()
        {
            TechState state = Board.State(_context.Player);
            var parts = new List<int>
            {
                _state.IsOverview ? 1 : 0,
                _state.Branch,
                _state.Picked,
                state.Goal,
                state.KnownCount,
                (int)Board.Year,
            };
            for (int branch = 0; branch < Board.Tree.Branches.Count; branch++)
            {
                parts.Add(state.Target(branch));
                parts.Add((int)state.FocusOf(branch));
            }

            parts.Add(_state.Picked >= 0 ? state.DesignOf(_state.Picked) : -1);
            return _context.Player + ":" + string.Join(",", parts);
        }
    }
}
