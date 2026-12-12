using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace GS.Unity.Map
{
    public static class HdHeightLoader
    {
        public static HdHeightGrid LoadBundled()
        {
            TextAsset asset = Resources.Load<TextAsset>("Map/hd/heights_L1");
            return new HdHeightGrid(asset.bytes, 1);
        }

        public static IEnumerator LoadExternal(IReadOnlyList<string> roots, int maxLevel, HdHeightSet set)
        {
            for (int level = 2; level <= maxLevel; level++)
            {
                for (int i = 0; i < roots.Count; i++)
                {
                    using UnityWebRequest request = UnityWebRequest.Get($"{roots[i]}/heights_L{level}.bin");
                    yield return request.SendWebRequest();
                    if (request.result == UnityWebRequest.Result.Success)
                    {
                        set.Add(new HdHeightGrid(request.downloadHandler.data, level));
                    }
                }
            }
        }
    }
}
