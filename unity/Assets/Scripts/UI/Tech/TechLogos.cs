using System.Collections.Generic;
using System.Linq;
using GS.Unity.Map;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    public static class TechLogos
    {
        private const int MostLogos = 360;

        private static readonly Dictionary<string, TechLogo> Logos = new Dictionary<string, TechLogo>();

        public static void Show(Image target, string techId)
        {
            foreach (TechLogo other in Logos.Values)
            {
                other.Leave(target);
            }

            if (!Logos.TryGetValue(techId, out TechLogo logo))
            {
                Trim();
                logo = new TechLogo(techId);
                Logos[techId] = logo;
                ForgeShop.Shared.Add(logo);
            }

            logo.Join(target);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Forget() => Logos.Clear();

        private static void Trim()
        {
            if (Logos.Count < MostLogos)
            {
                return;
            }

            foreach (var item in Logos.Where(entry => entry.Value.IsIdle).ToList())
            {
                item.Value.Release();
                Logos.Remove(item.Key);
            }
        }
    }
}
