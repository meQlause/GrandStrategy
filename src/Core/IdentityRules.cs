using System;
using System.Collections.Generic;
using System.Linq;

namespace GS.Core
{
    public sealed class IdentityRules
    {
        public IdentityRules(IReadOnlyDictionary<string, double> effects)
        {
            Effects = effects ?? throw new ArgumentNullException(nameof(effects));
        }

        public static IdentityRules None { get; } = new IdentityRules(new Dictionary<string, double>());

        public IReadOnlyDictionary<string, double> Effects { get; }

        public double NeutralAffinity { get; private set; } = 0.5;

        public double KinThreshold { get; private set; } = 0.6;

        public string SecularReligionId { get; private set; } = string.Empty;

        public IReadOnlyList<EthicsTrigger> EthicsTriggers { get; private set; } = Array.Empty<EthicsTrigger>();

        public bool IsActive => Effects.Values.Any(value => value > 0.0);

        public double Get(string key) => Effects.TryGetValue(key, out double value) ? value : 0.0;

        public IdentityRules WithThresholds(double neutralAffinity, double kinThreshold)
        {
            return new IdentityRules(Effects)
            {
                NeutralAffinity = neutralAffinity,
                KinThreshold = kinThreshold,
                SecularReligionId = SecularReligionId,
                EthicsTriggers = EthicsTriggers,
            };
        }

        public IdentityRules WithEthics(string secularReligionId, IReadOnlyList<EthicsTrigger> triggers)
        {
            return new IdentityRules(Effects)
            {
                NeutralAffinity = NeutralAffinity,
                KinThreshold = KinThreshold,
                SecularReligionId = secularReligionId ?? string.Empty,
                EthicsTriggers = triggers ?? Array.Empty<EthicsTrigger>(),
            };
        }
    }
}
