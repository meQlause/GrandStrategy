using System.Collections.Generic;
using System.Linq;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class OccupationView : IInsightView
    {
        private readonly SectionContext _context;
        private readonly RectTransform _column;
        private readonly List<OccupationCard> _cards = new List<OccupationCard>();
        private readonly GameObject _empty;

        public OccupationView(RectTransform column, SectionContext context)
        {
            _context = context;
            _column = column;
            SectionKit.Heading(column, "Pendudukan");
            _empty = SectionKit.Note(column, "Tidak ada wilayah yang diduduki.").transform.parent.gameObject;
        }

        public void Show(NationCard card)
        {
            List<OccupationReading> items = card.Occupations.ToList();
            _empty.SetActive(items.Count == 0);
            while (_cards.Count < items.Count)
            {
                _cards.Add(new OccupationCard(_column, _context));
            }

            for (int index = 0; index < _cards.Count; index++)
            {
                _cards[index].Show(index < items.Count ? items[index] : null, card);
            }
        }
    }
}
