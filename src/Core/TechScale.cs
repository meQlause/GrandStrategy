using System;

namespace GS.Core
{
    public static class TechScale
    {
        public static double Read(Country country, string target) =>
            (country ?? throw new ArgumentNullException(nameof(country))).Modifiers.Resolve(target, 1.0);

        public static double Edge(Country country, string target) => Read(country, target) - 1.0;
    }
}
