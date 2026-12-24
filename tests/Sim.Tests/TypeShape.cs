using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using GS.Core;

namespace GS.Tests.Sim
{
    internal static class TypeShape
    {
        private const BindingFlags Declared =
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        private const string AppendOnlyBlock = "SeriesBlock";

        public static IEnumerable<FieldInfo> FieldsOf(Type type)
        {
            for (Type? level = type; level != null && level != typeof(object); level = level.BaseType)
            {
                foreach (FieldInfo field in level.GetFields(Declared))
                {
                    yield return field;
                }
            }
        }

        public static string NameOf(FieldInfo field) =>
            field.Name.StartsWith('<')
                ? field.Name.Substring(1, field.Name.IndexOf('>', StringComparison.Ordinal) - 1)
                : field.Name;

        public static bool IsPlain(Type type) =>
            type.IsPrimitive || type.IsEnum || type.IsPointer || type == typeof(string) || type == typeof(decimal);

        public static bool IsCollection(Type type) =>
            type.IsArray || (type.IsGenericType && !IsSeries(type) && typeof(IEnumerable).IsAssignableFrom(type));

        public static bool IsUnordered(Type type) =>
            type.IsGenericType && type.GetGenericTypeDefinition() == typeof(HashSet<>);

        public static bool IsForeign(Type type)
        {
            bool isSystem = type.Namespace?.StartsWith("System", StringComparison.Ordinal) == true;
            bool isKept = IsCollection(type) || typeof(Delegate).IsAssignableFrom(type);
            return type.Name == AppendOnlyBlock || (isSystem && !isKept);
        }

        public static Type ItemOf(Type type)
        {
            if (type.IsArray)
            {
                return type.GetElementType()!;
            }

            return IsSlots(type) ? PairOf(type) : type.GetGenericArguments()[^1];
        }

        private static bool IsSeries(Type type) => type.GetGenericTypeDefinition() == typeof(PairedSeries<>);

        private static bool IsSlots(Type type) => type.GetGenericTypeDefinition() == typeof(SlotTable<,>);

        private static Type PairOf(Type type) => typeof(KeyValuePair<,>).MakeGenericType(type.GetGenericArguments());
    }
}
