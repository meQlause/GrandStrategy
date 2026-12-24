using System;
using System.Collections.Generic;
using DamageList = System.Collections.Generic.IReadOnlyList<GS.Core.DamageKind>;
using TheaterList = System.Collections.Generic.IReadOnlyList<GS.Core.TheaterRule>;

namespace GS.Core
{
    public sealed class BattlefieldRules
    {
        public BattlefieldRules(DamageList damage, TheaterList theaters, NavalRules? naval, MissileRules? missiles)
        {
            Damage = damage;
            Theaters = theaters;
            Naval = naval ?? NavalRules.None;
            Missiles = missiles ?? MissileRules.None;
        }

        public BattlefieldRules(DamageList damage, TheaterList theaters, NavalRules? naval = null)
        {
            Damage = damage;
            Theaters = theaters;
            Naval = naval ?? NavalRules.None;
            Missiles = MissileRules.None;
        }

        public static BattlefieldRules None { get; } =
            new BattlefieldRules(Array.Empty<DamageKind>(), Array.Empty<TheaterRule>(), NavalRules.None);

        public IReadOnlyList<DamageKind> Damage { get; }

        public IReadOnlyList<TheaterRule> Theaters { get; }

        public NavalRules Naval { get; }

        public MissileRules Missiles { get; }

        public NuclearRules Nuclear { get; private set; } = NuclearRules.None;

        public DroneRules Drones { get; private set; } = DroneRules.None;

        public BattlefieldRules WithNuclear(NuclearRules nuclear)
        {
            return new BattlefieldRules(Damage, Theaters, Naval, Missiles)
            {
                Nuclear = nuclear ?? NuclearRules.None,
                Drones = Drones,
            };
        }

        public BattlefieldRules WithDrones(DroneRules drones)
        {
            return new BattlefieldRules(Damage, Theaters, Naval, Missiles)
            {
                Nuclear = Nuclear,
                Drones = drones ?? DroneRules.None,
            };
        }
    }
}
