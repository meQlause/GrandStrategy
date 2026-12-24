using System;
using System.Collections.Generic;
using GS.Research;
using GS.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class TechDetail
    {
        private const float HeadHeight = 50f;
        private const float FootHeight = 40f;

        private readonly SectionContext _context;
        private readonly TechWindowState _state;
        private readonly RectTransform _column;
        private readonly ScrollRect _scroll;
        private readonly Button _goal;
        private Text _status;

        public TechDetail(RectTransform parent, SectionContext context, TechWindowState state)
        {
            _context = context;
            _state = state;
            Root = SectionKit.Well(parent, new Vector4(1f, 0f, 1f, 1f), Vector4.zero);
            _column = UiFactory.ScrollBox(Root, "Detail", Color.clear, out _scroll);
            var layout = _column.GetComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(0, 0, 0, 0);
            layout.spacing = UiMetrics.Units(4f);
            _goal = UiFactory.ActionButton(Root, "Goal", string.Empty, Aim, null, null, UiMetrics.Font(14f));
            var bottom = new Vector4(0f, 0f, 1f, 0f);
            UiPlace.Set(_goal.GetComponent<RectTransform>(), bottom, new Vector4(10f, 9f, -10f, 41f));
        }

        public RectTransform Root { get; }

        public Action Changed { get; set; }

        public Action<int> Jump { get; set; }

        private TechBoard Board => _context.Sim.Tech;

        public void Build()
        {
            foreach (Transform child in _column)
            {
                UnityEngine.Object.Destroy(child.gameObject);
            }

            TechNode node = Board.Tree.Nodes[_state.Picked];
            TechStatus status = Board.Status(_context.Player, node.Index);
            bool canAim = status == TechStatus.Open || status == TechStatus.Locked;
            _goal.gameObject.SetActive(canAim);
            bool isGoal = Board.State(_context.Player).Goal == node.Index;
            _goal.GetComponentInChildren<Text>().text = isGoal ? "Batalkan tujuan" : "Jadikan tujuan";
            UiButtonSkin.Apply(_goal, !isGoal);
            var inside = new Vector4(10f, canAim ? FootHeight + 6f : 9f, -10f, -8f);
            UiPlace.Set(_scroll.GetComponent<RectTransform>(), new Vector4(0f, 0f, 1f, 1f), inside);
            Head(node);
            TechNeedChips.Add(_column, Board, _context.Player, node, index => Jump?.Invoke(index));
            Designs(node, status);
            Tick();
        }

        public void Tick()
        {
            if (_status == null || _state.Picked < 0)
            {
                return;
            }

            TechStatus status = Board.Status(_context.Player, _state.Picked);
            double years = Board.YearsLeft(_context.Player, _state.Picked);
            _status.text = TechText.Status(status, Board.Progress(_context.Player, _state.Picked), years);
        }

        public void Rewind() => _scroll.verticalNormalizedPosition = 1f;

        private void Head(TechNode node)
        {
            RectTransform block = SectionKit.Block(_column, "Head", HeadHeight);
            Image medal = LeverArt.Piece(block, "medali");
            UiPlace.Set(medal.rectTransform, new Vector4(0f, 0.5f, 0f, 0.5f), new Vector4(0f, -22f, 44f, 22f));
            TechIcons.Show(TechNodeTile.Logo(medal.transform, UiPalette.BronzeLight), Board.Tree, node);
            Text title = LeverArt.Write(block, node.Name, 15f, new Vector4(50f, 18f, 0f, 0f));
            title.font = UiFactory.FontOf(UiFontRole.Heading);
            title.color = UiPalette.BronzeLight;
            title.resizeTextForBestFit = true;
            title.resizeTextMaxSize = title.fontSize;
            title.resizeTextMinSize = UiMetrics.Font(12f) - 2;
            title.verticalOverflow = VerticalWrapMode.Truncate;
            _status = LeverArt.Write(block, string.Empty, 12.5f, new Vector4(50f, 0f, 0f, -33f));
            _status.color = UiPalette.Muted;
        }

        private void Designs(TechNode node, TechStatus status)
        {
            bool isKnown = status == TechStatus.Known || status == TechStatus.DeadEnd;
            RectTransform block = SectionKit.Block(_column, "Pick", 17f);
            string caption = isKnown ? "Rancangan terpasang" : "Pilih rancangan";
            SectionKit.Write(block, caption, 12.5f).color = UiPalette.Muted;
            int own = Board.State(_context.Player).DesignOf(node.Index);
            for (int index = 0; index < node.Design.Directions.Count; index++)
            {
                if (isKnown && index != own)
                {
                    continue;
                }

                int picked = index;
                IReadOnlyList<TechGainReading> gains = Board.Gains(_context.Player, node.Index, index);
                TechDesignCard card = new TechDesignCard(node.Design.Directions[index], gains, index == own);
                card.Add(_column, isKnown ? (Action)null : () => Plan(node.TechId, picked));
            }

            if (!isKnown && own < 0)
            {
                SectionKit.Note(_column, "Belum memilih? Penelitimu yang memutuskan saat selesai.");
            }
        }

        private void Plan(string techId, int direction)
        {
            _context.Sim.Player.SetResearchDesign(_context.Player, techId, direction);
            Changed?.Invoke();
        }

        private void Aim()
        {
            TechNode node = Board.Tree.Nodes[_state.Picked];
            bool isGoal = Board.State(_context.Player).Goal == node.Index;
            _context.Sim.Player.SetResearchGoal(_context.Player, isGoal ? string.Empty : node.TechId);
            Changed?.Invoke();
        }
    }
}
