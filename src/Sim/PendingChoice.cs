using System.Collections.Generic;
using System.Linq;

namespace GS.Sim
{
    public sealed class PendingChoice
    {
        internal PendingChoice(HeldEvent held, long week)
        {
            InstanceId = held.Instance.InstanceId;
            EventId = held.Record.EventId;
            ScopeId = held.Record.ScopeId;
            Label = held.Record.Label;
            WeeksLeft = (int)(held.Deadline - week);
            Choices = held.Instance.Definition.Choices.Select(item => new ChoiceName(item)).ToList();
        }

        public string InstanceId { get; }

        public string EventId { get; }

        public string ScopeId { get; }

        public string Label { get; }

        public int WeeksLeft { get; }

        public IReadOnlyList<ChoiceName> Choices { get; }
    }
}
