using GS.Unity.Map;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class NationFlagSwatch
    {
        private const float Inset = 0.2f;

        private readonly Image _image;

        public NationFlagSwatch(Transform parent)
        {
            RectTransform flag = UiFactory.Panel(parent, "Flag", UiPalette.Bronze);
            flag.anchorMin = new Vector2(Inset, Inset);
            flag.anchorMax = new Vector2(1f - Inset, 1f - Inset);
            flag.offsetMin = Vector2.zero;
            flag.offsetMax = Vector2.zero;
            _image = flag.GetComponent<Image>();
            _image.sprite = UiSkin.Load("topeng_bulat");
        }

        public void Show(CountryColors colors, string countryId)
        {
            _image.color = colors.Of(countryId);
        }
    }
}
