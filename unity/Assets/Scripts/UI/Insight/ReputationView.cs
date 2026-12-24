using GS.Sim;
using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class ReputationView : IInsightView
    {
        private readonly FactBoxes _facts;
        private readonly MeterRow _reach;

        public ReputationView(RectTransform column, SectionContext context)
        {
            SectionKit.Heading(column, "Nama baik di dunia");
            _facts = new FactBoxes(column, "Reputasi", "Menyumbang", "Peringkat");
            _reach = new MeterRow(column, "kepercayaan", "Daya reputasi");
            Context = context;
        }

        private SectionContext Context { get; }

        public void Show(NationCard card)
        {
            double whole = card.Reputation + card.ReputationHalf;
            double share = whole > 0.0 ? card.Reputation / whole : 0.0;
            double given = share * card.ReputationWeight * 100.0;
            double most = card.ReputationWeight * 100.0;
            string gain = given.ToString("0.#", ChartFormat.Culture) + " poin";
            _facts.Show(0, card.Reputation.ToString("0", ChartFormat.Culture), "poin");
            _facts.Show(1, gain, $"pengaruh, paling banyak {most:0}");
            int rank = Context.Snapshot?.Ranking.Rank ?? 0;
            _facts.Show(2, "#" + rank, "kekuatan dunia");
            _reach.Show(share, "dari batas");
        }
    }
}
