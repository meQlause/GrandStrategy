using GS.Actors;
using Sources = System.Func<string, GS.Actors.IDecisionSource?>;

namespace GS.Sim
{
    internal sealed class SourceChooser
    {
        private readonly Sources? _custom;
        private readonly IDecisionSource _usual;

        public SourceChooser(Sources? custom, IDecisionSource usual)
        {
            _custom = custom;
            _usual = usual;
        }

        public IDecisionSource For(string countryId) => _custom?.Invoke(countryId) ?? _usual;
    }
}
