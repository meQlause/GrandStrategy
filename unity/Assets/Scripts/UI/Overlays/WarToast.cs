using System.Collections.Generic;
using GS.Unity.Map;
using GS.Unity.Sim;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class WarToast : MonoBehaviour
    {
        private const float Width = 330f;
        private const float Height = 66f;
        private const float FadeRate = 5f;
        private const float LongShow = 3f;
        private const float ShortShow = 1.3f;
        private const int Most = 4;

        private readonly Queue<(string Icon, string Title, string Line)> _waiting =
            new Queue<(string Icon, string Title, string Line)>();
        private GameSession _session;
        private WorldIdTable _table;
        private CanvasGroup _group;
        private RectTransform _card;
        private float _left;

        public void Initialize(WarStage stage, GameSession session, WorldIdTable table)
        {
            _session = session;
            _table = table;
            Build();
            stage.Reached += Announce;
        }

        private void Announce(WarMoment moment)
        {
            if (!moment.Involves(_session.PlayerCountryId))
            {
                return;
            }

            if (_waiting.Count >= Most)
            {
                _waiting.Dequeue();
            }

            _waiting.Enqueue(Text(moment));
            _left = Mathf.Min(_left, ShortShow * 0.3f);
        }

        private (string Icon, string Title, string Line) Text(WarMoment moment)
        {
            string actor = NameOf(moment.ActorId);
            string other = NameOf(moment.OtherId);
            switch (moment.Kind)
            {
                case WarMomentKind.Declared:
                    return ("front", "Perang dimulai", actor + " menyerang " + other);
                case WarMomentKind.Captured:
                    return ("bendera", "Provinsi direbut", actor + " merebut wilayah " + other);
                case WarMomentKind.Conquered:
                    return ("bendera", other + " runtuh", "Seluruh wilayahnya dikuasai " + actor);
                default:
                    return ("damai", "Perang berakhir", actor + " dan " + other + " berdamai");
            }
        }

        private string NameOf(string countryId) =>
            _table.TryById(countryId, out WorldCountryEntry entry) ? entry.name : countryId.ToUpperInvariant();

        private void Update()
        {
            float delta = Time.unscaledDeltaTime;
            _left -= delta;
            if (_left <= 0f && _waiting.Count > 0 && _group.alpha < 0.05f)
            {
                Show(_waiting.Dequeue());
            }

            float goal = _left > 0f ? 1f : 0f;
            _group.alpha = Mathf.MoveTowards(_group.alpha, goal, delta * FadeRate);
        }

        private void Show((string Icon, string Title, string Line) news)
        {
            _left = _waiting.Count > 0 ? ShortShow : LongShow;
            HudUi.Clear(_card);
            var left = new Vector4(0f, 0.5f, 0f, 0.5f);
            Image medal = HudMedal.Add(_card, news.Icon, 46f);
            UiPlace.Set(medal.rectTransform, left, new Vector4(10f, -23f, 56f, 23f));
            Text title = LeverArt.Write(_card, news.Title, 18f, new Vector4(66f, 32f, -10f, -6f));
            title.font = UiFactory.FontOf(UiFontRole.Title);
            Text line = LeverArt.Write(_card, news.Line, 13f, new Vector4(66f, 8f, -10f, -36f));
            line.color = UiPalette.Muted;
        }

        private void Build()
        {
            var host = new GameObject("WarToast", typeof(Canvas), typeof(CanvasScaler), typeof(CanvasGroup));
            host.transform.SetParent(transform, false);
            Canvas canvas = host.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1;
            CanvasScaler scaler = host.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            _group = host.GetComponent<CanvasGroup>();
            _group.alpha = 0f;
            _group.blocksRaycasts = false;
            _group.interactable = false;
            _card = UiFactory.Panel(host.transform, "Card", Color.white);
            UiSkin.Sliced(_card.GetComponent<Image>(), "kartu_kabar_penting");
            float top = -(UiMetrics.TopBarHeight + 14f);
            var box = new Vector4(-Width * 0.5f, top - Height, Width * 0.5f, top);
            UiPlace.Set(_card, new Vector4(0.5f, 1f, 0.5f, 1f), box);
        }
    }
}
