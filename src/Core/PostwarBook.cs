using System.Collections.Generic;
using System.Linq;

namespace GS.Core
{
    public sealed class PostwarBook : Forkable
    {
        private List<PostwarOccupation> _all = new List<PostwarOccupation>();

        public IReadOnlyList<PostwarOccupation> All => _all;

        public PostwarBook Clone()
        {
            var copy = new PostwarBook();
            copy._all.AddRange(_all.Select(item => item.Clone()));
            return copy;
        }

        public PostwarOccupation? Find(string occupiedId) => _all.FirstOrDefault(item => item.OccupiedId == occupiedId);

        public IEnumerable<PostwarOccupation> HeldBy(string occupierId) =>
            _all.Where(item => item.OccupierId == occupierId);

        public bool IsOccupied(string countryId) => Find(countryId) != null;

        public void Open(PostwarOccupation occupation)
        {
            _all.RemoveAll(item => item.OccupiedId == occupation.OccupiedId);
            _all.Add(occupation);
        }

        public void Close(PostwarOccupation occupation) => _all.Remove(occupation);

        protected internal override void Rewire(ForkMap map)
        {
            _all = map.Copy(_all, list => list.ConvertAll(item => map.Fork(item)));
        }
    }
}
