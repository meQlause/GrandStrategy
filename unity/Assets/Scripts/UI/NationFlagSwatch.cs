using GS.Unity.Map;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class NationFlagSwatch
    {
        private const float MinY = 0.10f;
        private const float MaxY = 0.90f;
        private const float MaxX = 0.14f;

        private readonly Image _image;

        public NationFlagSwatch(Transform parent)
        {
            RectTransform flag = UiFactory.BorderedPanel(parent, "Flag", UiFactory.AccentGold);
            flag.anchorMin = new Vector2(0f, MinY);
            flag.anchorMax = new Vector2(MaxX, MaxY);
            flag.offsetMin = Vector2.zero;
            flag.offsetMax = Vector2.zero;
            _image = flag.GetComponent<Image>();
        }

        public void Show(CountryColors colors, string countryId)
        {
            _image.color = colors.Of(countryId);
        }
    }
}
