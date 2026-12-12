using System.Collections.Generic;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class UnitLibrary
    {
        private readonly Dictionary<string, UnitModel> _models = new Dictionary<string, UnitModel>();
        private readonly CountryColors _colors;
        private readonly MapState _state;

        public UnitLibrary(CountryColors colors, MapState state)
        {
            _colors = colors;
            _state = state;
            Style = UnitStyleConfig.Load();
            Materials = new UnitMaterials(Style);
            foreach (UnitModelConfig config in Style.models)
            {
                _models[config.id] = UnitModel.Load(config);
            }
        }

        public UnitStyleConfig Style { get; }
        public UnitMaterials Materials { get; }

        public UnitLook Look(string unitId, CountrySnapshot snapshot, string countryId)
        {
            if (string.IsNullOrEmpty(unitId) || !_models.TryGetValue(unitId, out UnitModel model))
            {
                return null;
            }

            return new UnitLook(model, EraOf(snapshot), _colors.Of(countryId));
        }

        private int EraOf(CountrySnapshot snapshot)
        {
            UnitEraConfig[] eras = Style.eras;
            for (int index = 0; index < eras.Length - 1; index++)
            {
                if (eras[index].requires.Length > 0 && _state.Passes(snapshot, eras[index].requires))
                {
                    return index;
                }
            }

            return eras.Length - 1;
        }
    }
}
