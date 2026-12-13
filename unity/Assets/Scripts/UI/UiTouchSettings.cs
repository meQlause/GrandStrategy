using System;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    [Serializable]
    public sealed class UiTouchSettings
    {
        private const string ResourcePath = "UI/ui_touch";

        private static UiTouchSettings _current;

        public float closePadX = 28f;
        public float closePadY = 28f;
        public float minTouchHeight = 56f;

        public static UiTouchSettings Current => _current ??= Load();

        public void Widen(Graphic target)
        {
            if (target != null)
            {
                target.raycastPadding = new Vector4(-closePadX, -closePadY, -closePadX, -closePadY);
            }
        }

        private static UiTouchSettings Load()
        {
            TextAsset asset = Resources.Load<TextAsset>(ResourcePath);
            return asset != null ? JsonUtility.FromJson<UiTouchSettings>(asset.text) : new UiTouchSettings();
        }
    }
}
