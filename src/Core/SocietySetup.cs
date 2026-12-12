using System.Collections.Generic;

namespace GS.Core
{
    public sealed class SocietySetup
    {
        public SocietySetup(SocietyRules rules, IReadOnlyDictionary<string, SocialProfile> profiles)
        {
            Rules = rules;
            Profiles = profiles;
        }

        public SocietyRules Rules { get; }

        public IReadOnlyDictionary<string, SocialProfile> Profiles { get; }
    }
}
