using System.Collections.Generic;
using GS.Sim;

namespace GS.Unity.Map
{
    internal sealed class CrisisProvinces
    {
        private Dictionary<string, IReadOnlyList<string>> _before = new Dictionary<string, IReadOnlyList<string>>();
        private Dictionary<string, IReadOnlyList<string>> _chosen = new Dictionary<string, IReadOnlyList<string>>();
        private int _era;

        public void Begin(int era)
        {
            (_before, _chosen) = (_chosen, _before);
            _chosen.Clear();
            if (era != _era)
            {
                _era = era;
                _before.Clear();
            }
        }

        public IReadOnlyList<string> Pick(
            Simulation sim,
            string key,
            string countryId,
            (TroublePull Pull, float Severity) reach
        )
        {
            if (!_before.TryGetValue(key, out IReadOnlyList<string> found))
            {
                found = sim.PickProvinces(countryId, reach.Pull, reach.Severity);
            }

            _chosen[key] = found;
            return found;
        }
    }
}
