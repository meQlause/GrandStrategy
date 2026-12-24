using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using GS.Sim;

namespace GS.Tests.Sim
{
    internal sealed class WorldPrint
    {
        private readonly Dictionary<object, int> _places;
        private readonly ObjectGraph _graph;
        private readonly ISet<string> _unordered;

        public WorldPrint(ObjectGraph graph, IReadOnlyList<object> items, ISet<string> unordered)
        {
            _places = new Dictionary<object, int>(ReferenceEqualityComparer.Instance);
            _graph = graph;
            _unordered = unordered;
            foreach (object item in items)
            {
                _places[item] = _places.Count;
            }

            Lines = items.Select(Describe).ToList();
        }

        public IReadOnlyList<string> Lines { get; }

        private string Describe(object item)
        {
            string owner = _graph.WritersOf(item).FirstOrDefault() ?? item.GetType().Name;
            IEnumerable<string> parts = PartsOf(item);
            if (TypeShape.IsCollection(item.GetType()))
            {
                parts = ((IEnumerable)item).Cast<object?>().Select(Value);
                bool isLoose = _unordered.Contains(owner) || TypeShape.IsUnordered(item.GetType());
                parts = isLoose ? parts.OrderBy(part => part, StringComparer.Ordinal) : parts;
            }

            return owner + ":" + string.Join(",", parts);
        }

        private IEnumerable<string> PartsOf(object item)
        {
            if (item is IReadOnlyList<ChartPoint> line)
            {
                return line.SelectMany(FieldsIn);
            }

            return item is Delegate ? Enumerable.Empty<string>() : FieldsIn(item);
        }

        private IEnumerable<string> FieldsIn(object item) =>
            TypeShape.FieldsOf(item.GetType()).Select(field => Value(field.GetValue(item)));

        private string Value(object? value)
        {
            if (value == null)
            {
                return "-";
            }

            if (TypeShape.IsPlain(value.GetType()))
            {
                return value is double number
                    ? number.ToString("R", CultureInfo.InvariantCulture)
                    : string.Format(CultureInfo.InvariantCulture, "{0}", value);
            }

            return value.GetType().IsValueType
                ? "(" + string.Join(",", FieldsIn(value)) + ")"
                : "#" + _places.GetValueOrDefault(value, -1).ToString(CultureInfo.InvariantCulture);
        }
    }
}
