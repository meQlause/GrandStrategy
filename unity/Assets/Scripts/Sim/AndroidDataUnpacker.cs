using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace GS.Unity.Sim
{
    public static class AndroidDataUnpacker
    {
        private static readonly string[] ScenarioFiles =
        {
            "actors.json",
            "ai.json",
            "climate.json",
            "collapse.json",
            "countries.json",
            "diplomacy.json",
            "dollars.json",
            "events.json",
            "finance.json",
            "growth.json",
            "identity.json",
            "migration.json",
            "province-focus.json",
            "province-land.json",
            "rankings.json",
            "recipes.json",
            "relations.json",
            "research.json",
            "stocks.json",
            "technologies.json",
            "trade.json",
            "war.json",
            "world.json",
        };

        public static IEnumerator ResolveDirectory(
            string scenarioFolder,
            System.Action<string> onReady,
            System.Action<string> onProgress = null,
            System.Action<string> onError = null
        )
        {
            string streaming = Path.Combine(Application.streamingAssetsPath, scenarioFolder);
            if (!Application.streamingAssetsPath.Contains("://"))
            {
                onReady?.Invoke(streaming);
                yield break;
            }

            string targetDir = Path.Combine(Application.persistentDataPath, "scenarios", scenarioFolder);
            Directory.CreateDirectory(targetDir);
            for (int i = 0; i < ScenarioFiles.Length; i++)
            {
                string file = ScenarioFiles[i];
                onProgress?.Invoke($"Menyiapkan data dunia ({i + 1}/{ScenarioFiles.Length})...");
                string dst = Path.Combine(targetDir, file);
                string url = $"{Application.streamingAssetsPath}/{scenarioFolder}/{file}";
                using (UnityWebRequest req = UnityWebRequest.Get(url))
                {
                    yield return req.SendWebRequest();
                    if (req.result == UnityWebRequest.Result.Success)
                    {
                        File.WriteAllBytes(dst, req.downloadHandler.data);
                    }
                    else
                    {
                        onError?.Invoke($"Gagal membaca {file}: {req.error}");
                        yield break;
                    }
                }
            }

            onProgress?.Invoke("Membangun simulasi dunia...");
            yield return null;
            onReady?.Invoke(targetDir);
        }
    }
}
