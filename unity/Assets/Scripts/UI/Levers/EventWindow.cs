using System.Collections.Generic;
using System.IO;
using System.Linq;
using GS.Sim;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace GS.Unity.UI
{
    internal sealed class EventWindow
    {
        private readonly SectionContext _context;
        private readonly RectTransform _shade;
        private readonly Text _title;
        private readonly RawImage _picture;
        private readonly VideoPlayer _player;
        private readonly RectTransform _choices;
        private readonly HashSet<string> _seen = new HashSet<string>();

        public EventWindow(Transform parent, SectionContext context)
        {
            _context = context;
            _shade = UiFactory.Panel(parent, "EventShade", new Color(0f, 0f, 0f, 0.7f));
            UiFactory.Stretch(_shade);
            RectTransform card = UiFactory.Panel(_shade, "EventCard", UiPalette.Panel);
            var middle = new Vector4(0.5f, 0.5f, 0.5f, 0.5f);
            UiPlace.Set(card, middle, new Vector4(-380f, -170f, 380f, 170f));
            UiFrame.AddBorder(card);
            var top = new Vector4(0f, 1f, 1f, 1f);
            _title = UiFactory.Label(card, "Title", string.Empty, UiMetrics.Font(16f));
            _title.font = UiFactory.FontOf(UiFontRole.Title);
            UiPlace.Set(_title.rectTransform, top, new Vector4(16f, -46f, -60f, 0f));
            _picture = Picture(card, out _player);
            _choices = SectionKit.Area(
                card,
                "Choices",
                new Vector4(0f, 0f, 1f, 1f),
                new Vector4(350f, 12f, -12f, -50f)
            );
            HudUi.Column(_choices.gameObject, UiMetrics.Units(6f), 0);
            Close(card);
            _shade.gameObject.SetActive(false);
        }

        public void Reopen()
        {
            _seen.Clear();
            Offer();
        }

        public void Offer()
        {
            PendingChoice fresh = _context
                .Sim.Choices.PendingEvents()
                .FirstOrDefault(item => !_seen.Contains(item.InstanceId));
            if (fresh != null && !_shade.gameObject.activeSelf)
            {
                Show(fresh);
            }
        }

        private void Show(PendingChoice pending)
        {
            _seen.Add(pending.InstanceId);
            _title.text = $"{ChartData.Name(pending.Label)} · pilih dalam {pending.WeeksLeft} minggu";
            HudUi.Clear(_choices);
            foreach (ChoiceName choice in pending.Choices)
            {
                string id = choice.ChoiceId;
                var spec = new ActionSpec("kejadian", choice.Name, Outcome(choice)) { Run = () => Pick(pending, id) };
                ActionRow.Add(_choices, spec);
            }

            _shade.gameObject.SetActive(true);
            _shade.SetAsLastSibling();
            Play(ClipCatalog.Match(pending.Label));
        }

        private void Pick(PendingChoice pending, string choiceId)
        {
            Hide();
            _context.Order(world => world.Choices.ChooseEvent(pending.InstanceId, choiceId));
            _context.Session.ReleaseEvents();
        }

        private void Hide()
        {
            _player.Stop();
            _shade.gameObject.SetActive(false);
        }

        private void Play(string clip)
        {
            UiSound.Cue("video:" + System.IO.Path.GetFileNameWithoutExtension(clip));
            string url = Path.Combine(Application.streamingAssetsPath, "events", clip);
            bool isThere = url.Contains("://") || File.Exists(url);
            _picture.gameObject.SetActive(isThere);
            if (isThere)
            {
                _player.url = url;
                _player.Play();
            }
        }

        private string Outcome(ChoiceName choice)
        {
            var parts = choice
                .Stocks.Select(item => Effect(item.Key, item.Value))
                .Concat(choice.Targets.Select(target => "memengaruhi " + ChartData.Name(target).ToLowerInvariant()));
            string joined = string.Join(", ", parts);
            return joined.Length > 0 ? joined : "Tanpa akibat langsung";
        }

        private string Effect(string stockId, double amount)
        {
            if (stockId == "uang" && MoneyText.IsDollar)
            {
                return "Dana " + MoneyText.Change(_context.Sim.Dollars.Now(_context.Player, amount));
            }

            return $"{ChartData.Name(stockId)} {(amount > 0 ? "+" : "−")}{System.Math.Abs(amount)}";
        }

        private static RawImage Picture(RectTransform card, out VideoPlayer player)
        {
            var holder = new GameObject("Clip", typeof(RectTransform), typeof(RawImage), typeof(VideoPlayer));
            holder.transform.SetParent(card, false);
            var left = new Vector4(0f, 0f, 0f, 1f);
            UiPlace.Set((RectTransform)holder.transform, left, new Vector4(12f, 12f, 332f, -50f));
            var view = holder.GetComponent<RawImage>();
            player = holder.GetComponent<VideoPlayer>();
            player.playOnAwake = false;
            player.isLooping = true;
            player.renderMode = VideoRenderMode.RenderTexture;
            var target = new RenderTexture(640, 560, 0);
            player.targetTexture = target;
            view.texture = target;
            return view;
        }

        private void Close(RectTransform card)
        {
            Button later = UiFactory.ActionButton(card, "Later", "Nanti", Hide, null, null, UiMetrics.Font(13f));
            var corner = new Vector4(1f, 1f, 1f, 1f);
            UiPlace.Set(later.GetComponent<RectTransform>(), corner, new Vector4(-66f, -42f, -10f, -6f));
        }
    }
}
