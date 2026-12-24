using System;
using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class HideWhile : MonoBehaviour
    {
        private CanvasGroup _group;

        public Func<bool> IsBlocked { get; set; }

        public static void Attach(RectTransform target, Func<bool> isBlocked) =>
            target.gameObject.AddComponent<HideWhile>().IsBlocked = isBlocked;

        private void LateUpdate()
        {
            _group = _group != null ? _group : gameObject.AddComponent<CanvasGroup>();
            bool isShown = IsBlocked == null || !IsBlocked();
            _group.alpha = isShown ? 1f : 0f;
            _group.blocksRaycasts = isShown;
        }
    }
}
