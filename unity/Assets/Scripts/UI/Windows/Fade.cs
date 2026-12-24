using System.Collections;
using UnityEngine;

namespace GS.Unity.UI
{
    internal sealed class Fade : MonoBehaviour
    {
        private const float Seconds = 0.15f;

        private CanvasGroup _group;

        public static bool IsEnabled { get; set; } = true;

        public static void Attach(RectTransform target) => target.gameObject.AddComponent<Fade>();

        private void OnEnable()
        {
            _group = _group != null ? _group : gameObject.AddComponent<CanvasGroup>();
            _group.alpha = 1f;
            if (IsEnabled)
            {
                StartCoroutine(Appear());
            }
        }

        private IEnumerator Appear()
        {
            for (float time = 0f; time < Seconds; time += Time.unscaledDeltaTime)
            {
                _group.alpha = time / Seconds;
                yield return null;
            }

            _group.alpha = 1f;
        }
    }
}
