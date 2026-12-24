using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class UnitGroup
    {
        public Vector2 Spot;
        public Vector2 Normal = Vector2.up;
        public float Presence;
        public bool IsReady;
        public float GunTimer = 1f;
        public readonly WarLine Route = new WarLine();
        public readonly BattleUnit[] Attackers = new BattleUnit[10];
        public readonly BattleUnit[] Defenders = new BattleUnit[10];

        public Vector2 Side => new Vector2(Normal.y, -Normal.x);

        public Vector2 Local(float side, float ahead) => Spot + Side * side + Normal * ahead;
    }

    internal sealed class BattleUnit
    {
        public string Name;
        public string Weapon;
        public Vector2 Spot;
        public Vector2 Heading;
        public float Speed;
        public float Size;
        public float Recoil;
        public float Seed;
        public bool IsAlive;
    }
}
