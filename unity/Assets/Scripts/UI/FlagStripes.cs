using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    [Serializable]
    internal sealed class FlagDef
    {
        public string id;
        public bool upright;
        public string[] stripes;
    }

    [Serializable]
    internal sealed class FlagBook
    {
        public List<FlagDef> flags = new List<FlagDef>();

        public static FlagBook Load()
        {
            TextAsset asset = Resources.Load<TextAsset>("UI/ui_flags");
            return asset != null ? JsonUtility.FromJson<FlagBook>(asset.text) : new FlagBook();
        }
    }

    internal static class FlagStripes
    {
        public static void Paint(Transform face, FlagDef flag)
        {
            float share = 1f / flag.stripes.Length;
            for (int index = 0; index < flag.stripes.Length; index++)
            {
                ColorUtility.TryParseHtmlString(flag.stripes[index], out Color color);
                RectTransform stripe = UiFactory.Panel(face, "Stripe", color);
                float from = index * share;
                stripe.anchorMin = flag.upright ? new Vector2(from, 0f) : new Vector2(0f, 1f - from - share);
                stripe.anchorMax = flag.upright ? new Vector2(from + share, 1f) : new Vector2(1f, 1f - from);
                stripe.offsetMin = Vector2.zero;
                stripe.offsetMax = Vector2.zero;
                stripe.GetComponent<Image>().raycastTarget = false;
            }
        }
    }
}
