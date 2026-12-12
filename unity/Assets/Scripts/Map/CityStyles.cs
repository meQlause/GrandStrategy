using System.Collections.Generic;

namespace GS.Unity.Map
{
    public sealed class CityStyles
    {
        private readonly Dictionary<string, string> _byCountry = new Dictionary<string, string>();
        private readonly string _default;

        public CityStyles(CityKitConfig config)
        {
            _default = config.defaultStyle;
            foreach (KitStyleEntry style in config.styles)
            {
                foreach (string country in style.countries)
                {
                    _byCountry[country] = style.name;
                }
            }
        }

        public string StyleOf(string countryId)
        {
            return countryId != null && _byCountry.TryGetValue(countryId, out string style) ? style : _default;
        }
    }
}
