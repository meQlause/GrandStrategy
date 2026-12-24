using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace GS.Unity.UI
{
    internal sealed class EventModal
    {
        private const float VideoHeight = 180f;

        private readonly SheetWindow _window;
        private readonly EraThemeAndAudio _theme;
        private readonly Action _returnToMenu;
        private VideoPlayer _player;

        public EventModal(Transform root, EraThemeAndAudio theme, Action returnToMenu)
        {
            _theme = theme;
            _returnToMenu = returnToMenu;
            _window = new SheetWindow(root, false) { Closed = Stop };
        }

        public bool IsOpen => _window.IsOpen;

        public Action Closed { get; set; }

        public void Show(string title, string body, string clipFile)
        {
            _theme?.PlaySeal();
            _window.Clear();
            _window.Open("kejadian", title);
            PlayClip(clipFile);
            SheetList.Line(_window, body);
            SheetList.Action(_window, ("Ack", "buka_tutup", "Mengerti"), _window.Hide);
            SheetList.Action(_window, ("ToMenu", "negara", "Menu utama"), Leave);
        }

        private void Stop()
        {
            _player?.Stop();
            Closed?.Invoke();
        }

        private void Leave()
        {
            _window.Hide();
            _returnToMenu?.Invoke();
        }

        private void PlayClip(string clipFile)
        {
            _player = null;
            string url = Path.Combine(Application.streamingAssetsPath, "events", clipFile);
            bool isMissing = !url.Contains("://") && !File.Exists(url);
            if (isMissing || (_theme != null && _theme.LowGraphicsMode))
            {
                return;
            }

            RectTransform block = SectionKit.Block(_window.Body, "Video", VideoHeight);
            var view = new GameObject("View", typeof(RectTransform), typeof(RawImage), typeof(AspectRatioFitter));
            view.transform.SetParent(block, false);
            var fitter = view.GetComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            fitter.aspectRatio = 960f / 432f;
            var target = new RenderTexture(960, 432, 0);
            view.GetComponent<RawImage>().texture = target;
            _player = view.AddComponent<VideoPlayer>();
            _player.isLooping = true;
            _player.renderMode = VideoRenderMode.RenderTexture;
            _player.targetTexture = target;
            UiSound.Cue("video:" + Path.GetFileNameWithoutExtension(clipFile));
            _player.url = url;
            _player.Play();
        }
    }
}
