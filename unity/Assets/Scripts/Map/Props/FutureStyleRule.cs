using GS.Sim;

namespace GS.Unity.Map
{
    internal sealed class FutureStyleRule
    {
        private readonly MapState _state;
        private readonly MapCondition[] _conditions;

        public FutureStyleRule(MapState state, MapCondition[] conditions)
        {
            _state = state;
            _conditions = conditions;
        }

        public bool Applies(CountrySnapshot snapshot)
        {
            return snapshot != null && _conditions.Length > 0 && _state.Passes(snapshot, _conditions);
        }
    }
}
