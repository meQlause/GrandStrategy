using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class ForgeTicker : MonoBehaviour
    {
        private ForgeShop _shop;

        public static void Begin(ForgeShop shop)
        {
            var host = new GameObject("forge", typeof(ForgeTicker));
            DontDestroyOnLoad(host);
            host.GetComponent<ForgeTicker>()._shop = shop;
        }

        private void Update() => _shop?.Tick();
    }
}
