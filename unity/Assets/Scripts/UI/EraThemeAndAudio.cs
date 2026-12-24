using UnityEngine;

namespace GS.Unity.UI
{
    public sealed class EraThemeAndAudio : MonoBehaviour
    {
        public bool LowGraphicsMode { get; set; }

        public void PlaySeal() => UiSound.Cue("EraThemeAndAudio.PlaySeal");
    }
}
