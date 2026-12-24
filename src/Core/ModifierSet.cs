using System;
using System.Collections.Generic;

namespace GS.Core
{
    public sealed class ModifierSet : Forkable
    {
        private SlotTable<(string Source, string Target), Modifier> _modifiers;
        private Dictionary<string, (double Addend, double Multiplier)> _resolved;

        public ModifierSet()
        {
            _modifiers = new SlotTable<(string Source, string Target), Modifier>();
            _resolved = new Dictionary<string, (double Addend, double Multiplier)>();
        }

        private ModifierSet(ModifierSet source)
        {
            _modifiers = source._modifiers.Packed();
            _resolved = new Dictionary<string, (double Addend, double Multiplier)>(source._resolved);
        }

        public void Put(Modifier modifier)
        {
            Modifier checkedModifier = modifier ?? throw new ArgumentNullException(nameof(modifier));
            var key = (checkedModifier.Source, checkedModifier.TargetRecipeId);
            if (!IsHeld(key, checkedModifier.Multiplier, checkedModifier.Addend))
            {
                Store(key, checkedModifier);
            }
        }

        public void Put(string source, string target, double multiplier, double addend)
        {
            var key = (source, target);
            if (!IsHeld(key, multiplier, addend))
            {
                Store(key, new Modifier(source, target, multiplier, addend));
            }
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

        public double Shift(string target)
        {
            Resolve(target, 0.0);
            return _resolved[target].Addend;
        }

        public bool Holds(string source, string target) => _modifiers.ContainsKey((source, target));

        public Modifier? Find(string source, string target) =>
            _modifiers.TryGetValue((source, target), out Modifier? found) ? found : null;

        protected internal override void Rewire(ForkMap map)
        {
            _modifiers = map.Copy(_modifiers);
            _resolved = map.Copy(_resolved);
        }

        private bool IsHeld((string Source, string Target) key, double multiplier, double addend)
        {
            return _modifiers.TryGetValue(key, out Modifier? current)
                && Math.Abs(current.Addend - addend) <= 1e-12
                && Math.Abs(current.Multiplier - multiplier) <= 1e-12;
        }

        private void Store((string Source, string Target) key, Modifier modifier)
        {
            _modifiers[key] = modifier;
            _resolved.Remove(key.Target);
        }
    }
}
