using System.Collections.Generic;
using System.Linq;
using GS.Shapes;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class ForgeLibrary
    {
        private const string ResourcePath = "Map/forge";
        private const string World = "";
        private const int MostModels = 180;
        private const float RestSeconds = 20f;

        private readonly Dictionary<(ForgeKind, NationDesign, int, float), ForgeModel> _models =
            new Dictionary<(ForgeKind, NationDesign, int, float), ForgeModel>();
        private readonly Dictionary<(NationDesign, string, float), ForgePaint> _paints =
            new Dictionary<(NationDesign, string, float), ForgePaint>();
        private readonly ForgeBook _book = ForgeBook.Load(Resources.Load<TextAsset>(ResourcePath).text);
        private readonly MapState _state;

        public ForgeLibrary(MapState state)
        {
            _state = state;
        }

        public int Settled { get; private set; }

        public float LengthOf(string model) => _book.Kind(model)?.Length ?? 0f;

        public ForgeModel Find(string model, CountrySnapshot snapshot)
        {
            ForgeKind kind = _book.Kind(model);
            if (kind == null)
            {
                return null;
            }

            float age = _book.AgeOf(
                kind,
                tech => _state.Value(snapshot, "tech", tech) >= 1f,
                line => (int)_state.Value(snapshot, "tier", line)
            );
            return kind.IsMilitary && snapshot != null
                ? Hold(kind, _book.Nation(snapshot.CountryId, key => _state.Value(snapshot, "stock", key)), age)
                : Hold(kind, _book.Nation(World, null), age);
        }

        public ForgeModel FindAt(string model, float age)
        {
            ForgeKind kind = _book.Kind(model);
            return kind != null ? Hold(kind, _book.Nation(World, null), Mathf.Round(age * 2f) * 0.5f) : null;
        }

        private ForgeModel Hold(ForgeKind kind, NationDesign nation, float age)
        {
            var key = (kind, nation, nation.Version, age);
            if (!_models.TryGetValue(key, out ForgeModel model))
            {
                Trim();
                var order = new ForgeOrder(_book, kind, nation, age);
                model = new ForgeModel(order, PaintOf(kind, nation, age), ForgeShop.Shared, () => Settled++);
                _models[key] = model;
            }

            return model;
        }

        private ForgePaint PaintOf(ForgeKind kind, NationDesign nation, float age)
        {
            var key = (nation, kind.Domain, age);
            if (!_paints.TryGetValue(key, out ForgePaint paint))
            {
                paint = _book.Paint(nation, kind, age);
                _paints[key] = paint;
            }

            return paint;
        }

        private void Trim()
        {
            if (_models.Count < MostModels)
            {
                return;
            }

            float limit = Time.unscaledTime - RestSeconds;
            foreach (var item in _models.Where(entry => entry.Value.LastUsed < limit).ToList())
            {
                item.Value.Release();
                _models.Remove(item.Key);
            }
        }
    }
}
