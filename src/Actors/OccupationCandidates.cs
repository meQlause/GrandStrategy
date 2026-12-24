using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;

namespace GS.Actors
{
    public static class OccupationCandidates
    {
        public static IReadOnlyList<Candidate> Build(WarBook book, string occupierId)
        {
            WarBook source = book ?? throw new ArgumentNullException(nameof(book));
            return source
                .Postwar.By(occupierId)
                .SelectMany(item =>
                    new[]
                    {
                        Make(WarMoveKind.AnnexOccupied, item.OccupiedId),
                        Make(WarMoveKind.LeaveOccupied, item.OccupiedId),
                    }
                )
                .ToList();
        }

        private static Candidate Make(WarMoveKind kind, string targetId)
        {
            PeaceTerms terms = kind == WarMoveKind.AnnexOccupied ? PeaceTerms.KeepOccupied : PeaceTerms.StatusQuo;
            var move = new WarMove(kind, targetId, terms);
            var label = new CandidateLabel(CandidateKind.Peace, kind + ":" + targetId, 0.0, new List<LeverMove>());
            return new Candidate(label, new PolicyEdit(new Dictionary<string, int>(), null, move), 0.0, 0);
        }
    }
}
