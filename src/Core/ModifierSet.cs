using System;
using System.Collections.Generic;

namespace GS.Core
{
    public sealed class ModifierSet
    {
        private readonly Dictionary<(string Source, string Target), Modifier> _modifiers;
        private readonly Dictionary<string, (double Addend, double Multiplier)> _resolved;

        public ModifierSet()
        {
            _modifiers = new Dictionary<(string Source, string Target), Modifier>();
            _resolved = new Dictionary<string, (double Addend, double Multiplier)>();
        }

        private ModifierSet(ModifierSet source)
        {
            _modifiers = new Dictionary<(string Source, string Target), Modifier>(source._modifiers);
            _resolved = new Dictionary<string, (double Addend, double Multiplier)>(source._resolved);
        }

        public void Put(Modifier modifier)
        {
            Modifier checkedModifier = modifier ?? throw new ArgumentNullException(nameof(modifier));
            var key = (checkedModifier.Source, checkedModifier.TargetRecipeId);
            if (_modifiers.TryGetValue(key, out Modifier? current) && SameValues(current, checkedModifier))
            {
                return;
            }

            _modifiers[key] = checkedModifier;
            _resolved.Remove(checkedModifier.TargetRecipeId);
        }

        public ModifierSet Clone()
        {
            return new ModifierSet(this);
        }

        public void RemoveSource(string source)
        {
            List<(string Source, string Target)>? stale = null;
            foreach ((string Source, string Target) key in _modifiers.Keys)
            {
                if (key.Source == source)
                {
                    stale ??= new List<(string, string)>();
                    stale.Add(key);
                }
            }

            if (stale == null)
            {
                return;
            }

            foreach ((string Source, string Target) key in stale)
            {
                _resolved.Remove(key.Target);
                _modifiers.Remove(key);
            }
        }

        public double Resolve(string recipeId, double baseRate)
        {
            if (!_resolved.TryGetValue(recipeId, out (double Addend, double Multiplier) value))
            {
                double addend = 0.0;
                double multiplier = 1.0;
                foreach (Modifier modifier in _modifiers.Values)
                {
                    if (modifier.TargetRecipeId == recipeId)
                    {
                        addend += modifier.Addend;
                        multiplier *= modifier.Multiplier;
                    }
                }

                value = (addend, multiplier);
                _resolved[recipeId] = value;
            }

            return Math.Max(0.0, (baseRate + value.Addend) * value.Multiplier);
        }

        private static bool SameValues(Modifier current, Modifier next)
        {
            return Math.Abs(current.Addend - next.Addend) <= 1e-12
                && Math.Abs(current.Multiplier - next.Multiplier) <= 1e-12;
        }
    }
}
