using System.Collections.Generic;
using GS.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class SectionColumn
    {
        private readonly RectTransform _column;
        private readonly SectionContext _context;
        private readonly List<(SectionEntry Entry, IInsightView View)> _parts =
            new List<(SectionEntry, IInsightView)>();
        private readonly List<GameObject> _boxes = new List<GameObject>();
        private (Simulation Sim, string Country, SectionSlot Slot) _shown;

        public SectionColumn(RectTransform column, SectionContext context)
        {
            _column = column;
            _context = context;
        }

        public void Clear()
        {
            HudUi.Clear(_column);
            _boxes.Clear();
            _parts.Clear();
            _shown = default;
        }

        public void Show(SectionSlot slot)
        {
            var wanted = (_context.Sim, _context.Country, slot);
            if (_parts.Count == 0 || !_shown.Equals(wanted))
            {
                Open(slot);
                _shown = wanted;
            }

            NationCard card = _context.Session.Insight.Nation(_context.Country);
            for (int index = 0; index < _parts.Count; index++)
            {
                if (_parts[index].View == null)
                {
                    Rebuild(index);
                }
                else if (card != null)
                {
                    _parts[index].View.Show(card);
                }
            }
        }

        private void Open(SectionSlot slot)
        {
            Clear();
            foreach (SectionEntry entry in SectionCatalog.For(slot))
            {
                RectTransform box = Box();
                _boxes.Add(box.gameObject);
                _parts.Add((entry, entry.Open?.Invoke(box, _context)));
            }
        }

        private void Rebuild(int index)
        {
            int place = _boxes[index].transform.GetSiblingIndex();
            Object.Destroy(_boxes[index]);
            RectTransform box = Box();
            box.SetSiblingIndex(place);
            _boxes[index] = box.gameObject;
            _parts[index].Entry.Build(box, _context);
        }

        private RectTransform Box()
        {
            RectTransform box = UiFactory.Panel(_column, "Section", Color.clear);
            box.GetComponent<Image>().raycastTarget = false;
            HudUi.Column(box.gameObject, UiMetrics.Units(4f), 0);
            return box;
        }
    }
}
