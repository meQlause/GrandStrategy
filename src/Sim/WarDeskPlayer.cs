using System.Collections.Generic;
using System.Linq;
using GS.Actors;
using GS.Core;

namespace GS.Sim
{
    internal sealed partial class WarDesk
    {
        public IReadOnlyList<Candidate> PlayerMoves(Country country, int year) =>
            _models.War.IsActive
                ? Moves(country, year)
                    .Where(item => item.Edit.War != null && IsPlayerKind(item.Edit.War))
                    .Concat(OccupationCandidates.Build(_models.War.Book, country.CountryId))
                    .ToList()
                : new List<Candidate>();

        public bool TakePlayerMove(Country country, WarMove move, int year)
        {
            Candidate? match = PlayerMoves(country, year).FirstOrDefault(item => IsSame(item.Edit.War!, move));
            return match != null && Adopt(country, match, new List<ScoreTerm>(), year);
        }

        private static bool IsPlayerKind(WarMove move) =>
            move.Kind != WarMoveKind.Declare && move.Kind != WarMoveKind.Accept;

        private static bool IsSame(WarMove first, WarMove second) =>
            first.Kind == second.Kind && first.TargetId == second.TargetId && first.Terms == second.Terms;

        private bool IsForPlayer(PeaceOffer offer) =>
            offer.TargetId == _models.Diplomacy.PlayerCountryId && IsManual(offer.TargetId);

        private void Age(PeaceOffer offer)
        {
            if (!_models.IsLive(offer.TargetId) || !_awaiting.Add(offer))
            {
                _models.War.Book.Withdraw(offer);
            }
        }
    }
}
