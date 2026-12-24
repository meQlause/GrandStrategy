using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;

namespace GS.Actors
{
    public sealed class PolicyDesk : Forkable
    {
        private List<PendingChange> _pending = new List<PendingChange>();

        public int Count => _pending.Count;

        public bool IsReformist { get; set; }

        public void Add(PolicyEdit edit, int months)
        {
            _pending.Add(new PendingChange(edit ?? throw new ArgumentNullException(nameof(edit)), months));
        }

        public void Clear() => _pending.Clear();

        public IReadOnlyList<PolicyEdit> Advance()
        {
            var due = new List<PolicyEdit>();
            var waiting = new List<PendingChange>();
            foreach (PendingChange change in _pending)
            {
                if (change.MonthsLeft <= 0)
                {
                    due.Add(change.Edit);
                }
                else
                {
                    waiting.Add(new PendingChange(change.Edit, change.MonthsLeft - 1));
                }
            }

            _pending = waiting;
            return due;
        }

        public PolicyDesk Clone()
        {
            return new PolicyDesk { _pending = new List<PendingChange>(_pending), IsReformist = IsReformist };
        }

        protected override void Rewire(ForkMap map)
        {
            ForkMap forks = map ?? throw new ArgumentNullException(nameof(map));
            _pending = forks.Copy(_pending, list => list.ToList());
        }
    }
}
