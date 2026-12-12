using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    public sealed class EraThemeAndAudio : MonoBehaviour
    {
        private readonly List<Image> _panelSurfaces = new List<Image>();
        private readonly List<Image> _darkSurfaces = new List<Image>();
        private readonly List<Image> _accentSurfaces = new List<Image>();
        private readonly List<Outline> _outlines = new List<Outline>();
        private readonly List<Text> _inkTexts = new List<Text>();
        private AudioSource _audio;
        private AudioClip _clickClip;
        private AudioClip _sealClip;
        private int _currentEra = -1;

        public bool SoundEnabled { get; set; } = true;
        public bool LowGraphicsMode { get; set; }

        public string EraName => _currentEra == 2 ? "Hologram" : (_currentEra == 1 ? "Digital" : "Atlas");

        public void Initialize()
        {
            _audio = gameObject.AddComponent<AudioSource>();
            _audio.playOnAwake = false;
            _clickClip = BuildToneClip("Click", 540f, 0.045f, 0.14f);
            _sealClip = BuildToneClip("Seal", 260f, 0.11f, 0.22f);
        }

        public void RegisterSurfaces(Transform root)
        {
            _panelSurfaces.Clear();
            _darkSurfaces.Clear();
            _accentSurfaces.Clear();
            _outlines.Clear();
            _inkTexts.Clear();
            foreach (Image img in root.GetComponentsInChildren<Image>(true))
            {
                if (img.color == UiFactory.PaperPanel)
                {
                    _panelSurfaces.Add(img);
                }
                else if (img.color == UiFactory.PaperDark)
                {
                    _darkSurfaces.Add(img);
                }
                else if (img.color == UiFactory.AccentGold)
                {
                    _accentSurfaces.Add(img);
                }
            }

            foreach (Outline ol in root.GetComponentsInChildren<Outline>(true))
            {
                _outlines.Add(ol);
            }

            foreach (Text txt in root.GetComponentsInChildren<Text>(true))
            {
                if (txt.color == UiFactory.TextLight)
                {
                    _inkTexts.Add(txt);
                }
            }
        }

        public void ApplyEraForAiTier(int aiTier)
        {
            int era = aiTier >= 4 ? 2 : (aiTier >= 2 ? 1 : 0);
            if (era == _currentEra)
            {
                return;
            }

            _currentEra = era;
            Color panel =
                era == 2
                    ? new Color(0.086f, 0.047f, 0.235f, 0.88f)
                    : (era == 1 ? new Color(0.078f, 0.149f, 0.227f, 0.90f) : UiFactory.PaperPanel);
            Color dark =
                era == 2
                    ? new Color(0.110f, 0.065f, 0.290f, 0.92f)
                    : (era == 1 ? new Color(0.102f, 0.192f, 0.286f, 0.94f) : UiFactory.PaperDark);
            Color accent =
                era == 2
                    ? new Color(0.494f, 0.941f, 1.0f, 1f)
                    : (era == 1 ? new Color(0.384f, 0.784f, 1.0f, 1f) : UiFactory.AccentGold);
            Color border =
                era == 2
                    ? new Color(0.494f, 0.941f, 1.0f, 0.72f)
                    : (era == 1 ? new Color(0.588f, 0.831f, 1.0f, 0.55f) : UiFactory.BorderInk);
            Color ink =
                era == 2
                    ? new Color(0.902f, 0.976f, 1.0f, 1f)
                    : (era == 1 ? new Color(0.914f, 0.953f, 0.984f, 1f) : UiFactory.TextLight);

            ApplyList(_panelSurfaces, panel);
            ApplyList(_darkSurfaces, dark);
            ApplyList(_accentSurfaces, accent);
            for (int i = 0; i < _outlines.Count; i++)
            {
                if (_outlines[i] != null)
                {
                    _outlines[i].effectColor = border;
                }
            }

            for (int i = 0; i < _inkTexts.Count; i++)
            {
                if (_inkTexts[i] != null)
                {
                    _inkTexts[i].color = ink;
                }
            }
        }

        public void PlayClick()
        {
            if (SoundEnabled && _audio != null && _clickClip != null)
            {
                _audio.PlayOneShot(_clickClip);
            }
        }

        public void PlaySeal()
        {
            if (SoundEnabled && _audio != null && _sealClip != null)
            {
                _audio.PlayOneShot(_sealClip);
            }
        }

        private static void ApplyList(List<Image> list, Color col)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] != null)
                {
                    list[i].color = col;
                }
            }
        }

        private static AudioClip BuildToneClip(string name, float freq, float seconds, float volume)
        {
            int rate = 22050;
            int samples = Mathf.Max(64, Mathf.RoundToInt(rate * seconds));
            var data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / rate;
                float env = 1f - ((float)i / samples);
                data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * env * volume;
            }

            AudioClip clip = AudioClip.Create(name, samples, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
