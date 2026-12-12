using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class UnitLook
    {
        public UnitLook(UnitModel model, int era, Color team)
        {
            Model = model;
            Era = era;
            Team = team;
        }

        public UnitModel Model { get; }
        public int Era { get; }
        public Color Team { get; }
    }
}
