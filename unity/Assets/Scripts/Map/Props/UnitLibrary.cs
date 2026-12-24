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
            Forge = new ForgeLibrary(state);
            foreach (UnitModelConfig config in Style.models)
            {
                _models[config.id] = new UnitModel(config);
            }
        }

        public UnitStyleConfig Style { get; }
        public UnitMaterials Materials { get; }
        public ForgeLibrary Forge { get; }

        public UnitLook Look(string unitId, CountrySnapshot snapshot, string countryId)
        {
            UnitModel model = ModelOf(unitId);
            if (model == null)
            {
                return null;
            }

            return new UnitLook(model, EraOf(snapshot), _colors.Of(countryId), Forge.Find(unitId, snapshot));
        }

        public PropBody Body(UnitLook look, int lod, bool isFree = false)
        {
            ForgeModel model = look.Forged;
            if (model == null || model.IsFailed)
            {
                return new PropBody(look.Model.Lod(lod), Materials.Unit(look.Model, lod, look));
            }

            CivilGround ground = isFree ? CivilGround.Fixed : CivilGround.Origin;
            Material material = Materials.Forge.Of(model.Paint, look.Team, ground, look.IsBurnt);
            return new PropBody(model.Lod(lod), material);
        }

        private UnitModel ModelOf(string unitId)
        {
            if (string.IsNullOrEmpty(unitId))
            {
                return null;
            }

            if (!_models.TryGetValue(unitId, out UnitModel model))
            {
                float length = Forge.LengthOf(unitId);
                model = length > 0f ? new UnitModel(new UnitModelConfig { id = unitId, length = length }) : null;
                _models[unitId] = model;
            }

            return model;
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
