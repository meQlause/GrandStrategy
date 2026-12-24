using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace GS.Tests.Sim
{
    internal sealed class ObjectGraph
    {
        private readonly Dictionary<object, HashSet<string>> _writers;

        private readonly List<object> _order = new List<object>();
        private readonly ObjectGraph? _outside;

        public ObjectGraph(ObjectGraph? outside, params object[] roots)
        {
            _writers = new Dictionary<object, HashSet<string>>(ReferenceEqualityComparer.Instance);
            _outside = outside;
            foreach (object root in roots)
            {
                Visit(root, typeof(object), root.GetType().Name);
            }

            for (int index = 0; index < _order.Count; index++)
            {
                Expand(_order[index]);
            }
        }

        public IReadOnlyList<object> Items => _order;

        public bool Has(object item) => _writers.ContainsKey(item);

        public IEnumerable<string> WritersOf(object item) => _writers[item];

        private void Visit(object? item, Type declared, string label)
        {
            if (item == null || TypeShape.IsPlain(item.GetType()) || _outside?.Has(item) == true)
            {
                return;
            }

            if (item.GetType().IsValueType)
            {
                VisitFields(item, label);
                return;
            }

            if (TypeShape.IsForeign(item.GetType()))
            {
                return;
            }

            Remember(item, TypeShape.IsCollection(declared) && !declared.IsInterface ? label : null);
        }

        private void Remember(object item, string? writer)
        {
            if (!_writers.TryGetValue(item, out HashSet<string>? writers))
            {
                writers = new HashSet<string>();
                _writers.Add(item, writers);
                _order.Add(item);
            }

            if (writer != null)
            {
                writers.Add(writer);
            }
        }

        private void Expand(object item)
        {
            Type type = item.GetType();
            string label = _writers[item].FirstOrDefault() ?? type.Name;
            if (item is Delegate action)
            {
                Visit(action.Target, typeof(object), label);
            }
            else if (item is IDictionary table)
            {
                VisitAll(table.Keys, type.GetGenericArguments()[0], label);
                VisitAll(table.Values, type.GetGenericArguments()[1], label);
            }
            else if (TypeShape.IsCollection(type))
            {
                VisitAll((IEnumerable)item, TypeShape.ItemOf(type), label);
            }
            else
            {
                VisitFields(item, type.Name);
            }
        }

        private void VisitAll(IEnumerable items, Type declared, string label)
        {
            if (TypeShape.IsPlain(declared))
            {
                return;
            }

            foreach (object? item in items)
            {
                Visit(item, declared, label);
            }
        }

        private void VisitFields(object item, string label)
        {
            foreach (FieldInfo field in TypeShape.FieldsOf(item.GetType()))
            {
                if (!TypeShape.IsPlain(field.FieldType))
                {
                    Visit(field.GetValue(item), field.FieldType, label + "." + TypeShape.NameOf(field));
                }
            }
        }
    }
}
