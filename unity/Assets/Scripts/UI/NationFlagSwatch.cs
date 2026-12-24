using GS.Unity.Map;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class NationFlagSwatch
    {
        private const float Inset = 0.2f;

        private readonly Image _image;
        private readonly FlagBook _book = FlagBook.Load();
        private string _painted;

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

        public bool Show(CountryColors colors, string countryId)
        {
            FlagDef flag = _book.flags.Find(entry => entry.id == countryId);
            _image.color = flag != null ? Color.white : colors.Of(countryId);
            if (flag != null && _painted != countryId)
            {
                Mask mask = _image.gameObject.AddComponent<Mask>();
                mask.showMaskGraphic = false;
                FlagStripes.Paint(_image.transform, flag);
                _painted = countryId;
            }

            return flag != null;
        }
    }
}
