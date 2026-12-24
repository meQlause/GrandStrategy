using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class UnitLook
    {
        public UnitLook(UnitModel model, int era, Color team, ForgeModel forged = null)
        {
            Forged = forged;
            Model = model;
            Era = era;
            Team = team;
        }

        public UnitModel Model { get; }
        public int Era { get; }
        public Color Team { get; }
        public ForgeModel Forged { get; }
        public bool IsBurnt { get; private set; }

        public UnitLook Burnt(Color soot) => new UnitLook(Model, Era, soot, Forged) { IsBurnt = true };
    }
}
