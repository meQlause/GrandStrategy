using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json.Linq;

namespace GS.Shapes
{
    internal sealed class ShapeOpReader
    {
        private readonly Dictionary<string, Func<JToken, JObject, IShapeOp>> _makers;

        public ShapeOpReader(ShapeCatalog catalog)
        {
            _makers = new Dictionary<string, Func<JToken, JObject, IShapeOp>>
            {
                ["box"] = (main, source) => BoxOf(main, source),
                ["prism"] = (main, source) => PrismOf(FormulaToken.Rows(main), source),
                ["loft"] = (main, source) => new LoftOp(FormulaToken.Rows(main), Sides(source, 12f)),
                ["hull"] = (main, source) =>
                    new HullOp(FormulaToken.Rows(main), FormulaToken.Read(source["smooth"], ShapeBrush.Crisp)),
                ["lathe"] = (main, source) =>
                    new LatheOp(FormulaToken.Rows(main), Sides(source, 12f), FormulaToken.Read(source["phase"], 0f)),
                ["wing"] = (main, source) => new WingOp(FormulaToken.Rows(main)),
                ["tube"] = (main, source) => TubeOf(main, source),
                ["belt"] = (main, source) => BeltOf(main, source),
                ["greeble"] = (main, source) => GreebleOf(main, source),
                ["use"] = (main, source) => new UseOp(catalog, main.ToString()),
            };
        }

        public IShapeOp? Read(JObject source)
        {
            foreach (KeyValuePair<string, Func<JToken, JObject, IShapeOp>> maker in _makers)
            {
                JToken? main = source[maker.Key];
                if (main != null)
                {
                    return maker.Value(main, source);
                }
            }

            return source["parts"] != null ? null : throw new InvalidDataException("part has no shape: " + source);
        }

        private static Formula Sides(JObject source, float fallback) => FormulaToken.Read(source["sides"], fallback);

        private static PrismOp BoxOf(JToken main, JObject source)
        {
            Formula[] size = FormulaToken.Row(main, 1f);
            var right = new Formula(scope => size[0].Read(scope) * 0.5f);
            var left = new Formula(scope => size[0].Read(scope) * -0.5f);
            var far = new Formula(scope => size[1].Read(scope) * 0.5f);
            var near = new Formula(scope => size[1].Read(scope) * -0.5f);
            var corners = new List<Formula[]>
            {
                new[] { left, near },
                new[] { right, near },
                new[] { right, far },
                new[] { left, far },
            };
            Formula bevel = FormulaToken.Read(source["bevel"], 0f);
            var spec = new PrismSpec(ShapePlane.Top, size[2], bevel, FormulaToken.Read(source["corner"], 0f));
            return new PrismOp(corners, FormulaToken.Rows(source["rows"]), spec);
        }

        private static PrismOp PrismOf(IReadOnlyList<Formula[]> outline, JObject source)
        {
            ShapePlane plane = source["plane"] is JToken named
                ? Enum.Parse<ShapePlane>(named.ToString(), true)
                : ShapePlane.Top;
            Formula thick = FormulaToken.Read(source["thick"], 1f);
            Formula bevel = FormulaToken.Read(source["bevel"], 0f);
            var spec = new PrismSpec(plane, thick, bevel, FormulaToken.Read(source["corner"], 0f));
            return new PrismOp(outline, FormulaToken.Rows(source["rows"]), spec);
        }

        private static TubeOp TubeOf(JToken main, JObject source)
        {
            Formula radius = FormulaToken.Read(source["radius"], 0.1f);
            var path = new TubePath(FormulaToken.Rows(main), radius, FormulaToken.Read(source["steps"], 0f));
            return new TubeOp(path, Sides(source, 6f), source["loop"] != null);
        }

        private static BeltOp BeltOf(JToken main, JObject source)
        {
            Formula width = FormulaToken.Read(source["width"], 0.5f);
            Formula thick = FormulaToken.Read(source["thick"], 0.05f);
            Formula links = FormulaToken.Read(source["links"], 30f);
            var spec = new BeltSpec(width, thick, links, FormulaToken.Read(source["cleat"], 0.03f));
            return new BeltOp(FormulaToken.Rows(main), spec);
        }

        private static GreebleOp GreebleOf(JToken main, JObject source)
        {
            Formula[] field = FormulaToken.Row(main, 0f);
            Formula[] size = FormulaToken.Row(source["size"], 0.1f);
            Formula amount = FormulaToken.Read(source["amount"], 8f);
            return new GreebleOp(field, size, amount, FormulaToken.Read(source["key"], 1f));
        }
    }
}
