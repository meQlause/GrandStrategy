using System.Collections.Generic;
using System.Linq;
using GS.Sim;

namespace GS.Unity.Map
{
    internal static class WarMomentFinder
    {
        public static List<WarMoment> Between(WarFrame before, WarFrame after)
        {
            var moments = new List<WarMoment>();
            foreach (KeyValuePair<string, FrontReading> item in after.Fronts)
            {
                if (!before.Fronts.ContainsKey(item.Key))
                {
                    FrontReading front = item.Value;
                    moments.Add(Make(WarMomentKind.Declared, item.Key, (front.SideA, front.SideB)));
                }
            }

            foreach (KeyValuePair<string, FrontReading> item in before.Fronts)
            {
                Follow(item.Key, item.Value, (before, after), moments);
            }

            return moments;
        }

        private static void Follow(
            string key,
            FrontReading front,
            (WarFrame Before, WarFrame After) step,
            List<WarMoment> moments
        )
        {
            var ahead = (front.SideA, front.SideB);
            var back = (front.SideB, front.SideA);
            if (step.After.Fronts.ContainsKey(key))
            {
                AddTaken(key, ahead, step, moments);
                AddTaken(key, back, step, moments);
                return;
            }

            bool isAhead = HasFallen(ahead, step);
            if (isAhead || HasFallen(back, step))
            {
                AddTaken(key, isAhead ? ahead : back, step, moments);
                moments.Add(Make(WarMomentKind.Conquered, key, isAhead ? ahead : back));
                return;
            }

            moments.Add(Make(WarMomentKind.Ended, key, ahead));
        }

        private static void AddTaken(
            string key,
            (FrontForce Winner, FrontForce Loser) pair,
            (WarFrame Before, WarFrame After) step,
            List<WarMoment> moments
        )
        {
            foreach (string province in pair.Loser.Held)
            {
                if (KeeperOf(province, step) == pair.Winner.CountryId)
                {
                    WarMoment moment = Make(WarMomentKind.Captured, key, pair);
                    moment.ProvinceId = province;
                    moments.Add(moment);
                }
            }
        }

        private static bool HasFallen(
            (FrontForce Winner, FrontForce Loser) pair,
            (WarFrame Before, WarFrame After) step
        ) =>
            pair.Loser.Held.Count > 0
            && pair.Loser.Held.All(id => KeeperOf(id, step) == pair.Winner.CountryId);

        private static string KeeperOf(string provinceId, (WarFrame Before, WarFrame After) step)
        {
            if (step.After.TryMoved(provinceId, out GroundReading now))
            {
                return now.ControllerId;
            }

            return step.Before.TryMoved(provinceId, out GroundReading old) ? old.HomeId : string.Empty;
        }

        private static WarMoment Make(WarMomentKind kind, string key, (FrontForce Actor, FrontForce Other) pair) =>
            new WarMoment(kind, key, pair.Actor.CountryId, pair.Other.CountryId);
    }
}
