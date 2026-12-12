using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Networking;

namespace GS.Unity.Map
{
    [Serializable]
    internal sealed class HdTileIndexDto
    {
        public int[] keys;
    }

    public sealed class HdTileCache
    {
        private const int AnisoLevel = 8;

        private readonly MonoBehaviour _host;
        private readonly TerrainHdSettings _settings;
        private readonly Dictionary<int, HdTile> _loaded = new Dictionary<int, HdTile>();
        private readonly HashSet<int> _pending = new HashSet<int>();
        private readonly List<string> _roots = new List<string>();
        private readonly List<HashSet<int>> _indexes = new List<HashSet<int>>();
        private readonly TextureFormat _format = HdTileFormat.Runtime;

        public HdTileCache(MonoBehaviour host, TerrainHdSettings settings)
        {
            _host = host;
            _settings = settings;
            AddRoot(Path.Combine(Application.streamingAssetsPath, "hd"));
            if (!string.IsNullOrEmpty(settings.externalRoot))
            {
                AddRoot(settings.externalRoot);
            }
        }

        public IReadOnlyList<string> Roots => _roots;
        public bool Ready { get; private set; }
        public int LoadedCount => _loaded.Count;

        public IEnumerator LoadIndexes()
        {
            for (int i = 0; i < _roots.Count; i++)
            {
                string url = $"{_roots[i]}/{HdTileFormat.FolderFor(_format)}/index.json";
                using UnityWebRequest request = UnityWebRequest.Get(url);
                yield return request.SendWebRequest();
                if (request.result == UnityWebRequest.Result.Success)
                {
                    _indexes[i].UnionWith(JsonUtility.FromJson<HdTileIndexDto>(request.downloadHandler.text).keys);
                }
            }

            Ready = true;
        }

        public bool Exists(int level, int tileU, int tileV)
        {
            return SourceOf(HdTileFormat.Key(level, tileU, tileV)) >= 0;
        }

        public HdTile Get(int level, int tileU, int tileV, int frame)
        {
            if (_loaded.TryGetValue(HdTileFormat.Key(level, tileU, tileV), out HdTile tile))
            {
                tile.LastUsedFrame = frame;
                return tile;
            }

            return null;
        }

        public void Request(int level, int tileU, int tileV, int frame)
        {
            int key = HdTileFormat.Key(level, tileU, tileV);
            int source = SourceOf(key);
            if (source < 0 || _loaded.ContainsKey(key) || _pending.Contains(key))
            {
                return;
            }

            if (_pending.Count < _settings.maxConcurrentLoads)
            {
                _pending.Add(key);
                _host.StartCoroutine(Load(key, source, $"L{level}/{tileU}_{tileV}", frame));
            }
        }

        public void Trim(int frame)
        {
            while (_loaded.Count > _settings.cacheMaxTiles && EvictOldest(frame)) { }
        }

        private void AddRoot(string root)
        {
            _roots.Add(HdTileFormat.ToUrl(root));
            _indexes.Add(new HashSet<int>());
        }

        private int SourceOf(int key)
        {
            for (int i = _indexes.Count - 1; i >= 0; i--)
            {
                if (_indexes[i].Contains(key))
                {
                    return i;
                }
            }

            return -1;
        }

        private bool EvictOldest(int frame)
        {
            int oldestKey = -1;
            int oldestFrame = frame - _settings.evictIdleFrames;
            foreach (KeyValuePair<int, HdTile> pair in _loaded)
            {
                if (pair.Value.LastUsedFrame < oldestFrame)
                {
                    oldestFrame = pair.Value.LastUsedFrame;
                    oldestKey = pair.Key;
                }
            }

            if (oldestKey < 0)
            {
                return false;
            }

            _loaded[oldestKey].Release();
            _loaded.Remove(oldestKey);
            return true;
        }

        private IEnumerator Load(int key, int source, string relative, int frame)
        {
            string url = $"{_roots[source]}/{HdTileFormat.FolderFor(_format)}/{relative}.bin";
            using UnityWebRequest request = UnityWebRequest.Get(url);
            yield return request.SendWebRequest();
            _pending.Remove(key);
            if (request.result == UnityWebRequest.Result.Success)
            {
                _loaded[key] = new HdTile(BuildPlanes(request.downloadHandler.data)) { LastUsedFrame = frame };
            }
        }

        private Texture2D[] BuildPlanes(byte[] data)
        {
            int size = BitConverter.ToInt32(data, 0);
            int stride = (data.Length - HdTileFormat.HeaderBytes) / HdTileFormat.PlaneCount;
            var planes = new Texture2D[HdTileFormat.PlaneCount];
            for (int i = 0; i < planes.Length; i++)
            {
                bool linear = i != HdTileFormat.ShadePlane;
                var texture = new Texture2D(size, size, _format, true, linear)
                {
                    wrapMode = TextureWrapMode.Clamp,
                    anisoLevel = AnisoLevel,
                };
                NativeArray<byte> raw = texture.GetRawTextureData<byte>();
                NativeArray<byte>.Copy(data, HdTileFormat.HeaderBytes + i * stride, raw, 0, stride);
                texture.Apply(false, true);
                planes[i] = texture;
            }

            return planes;
        }
    }
}
