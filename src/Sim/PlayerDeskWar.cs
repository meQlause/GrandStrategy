using System.Collections.Generic;
using GS.Actors;
using GS.Core;

namespace GS.Sim
{
    public sealed partial class PlayerDesk
    {
        internal bool DeclareWarDirect(string id, string target)
        {
            WarBook book = _models.War.Book;
            bool isBarred = book.IsAtWar(id) || book.Postwar.IsOccupied(id) || book.Postwar.IsOccupied(target);
            if (id == target || !_models.IsLive(id) || !_models.IsLive(target) || isBarred)
            {
                return false;
            }

            var move = new WarMove(WarMoveKind.Declare, target, PeaceTerms.StatusQuo);
            _models.War.Apply(move, id, new List<ScoreTerm>());
            return true;
        }

        internal bool OfferPeaceDirect(string id, string target)
        {
            if (_models.War.Book.FrontBetween(id, target) == null)
            {
                return false;
            }

            _models.War.Offer(new WarMove(WarMoveKind.Propose, target, PeaceTerms.StatusQuo), id);
            return true;
        }
    }
}
