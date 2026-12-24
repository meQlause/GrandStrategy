using System.Collections.Generic;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class CrisisModels
    {
        private const string ResourcePath = "Map/crisis_models";

        private readonly Dictionary<string, CrisisModelConfig> _configs = new Dictionary<string, CrisisModelConfig>();
        private readonly Dictionary<string, PropMesh> _meshes = new Dictionary<string, PropMesh>();

        public CrisisModels()
        {
            var asset = Resources.Load<TextAsset>(ResourcePath);
            CrisisModelBook book =
                asset != null ? JsonUtility.FromJson<CrisisModelBook>(asset.text) : new CrisisModelBook();
            foreach (CrisisModelConfig model in book.models)
            {
                _configs[model.id] = model;
            }
        }

        public PropMesh Get(string id)
        {
            if (!_meshes.TryGetValue(id, out PropMesh mesh))
            {
                mesh = _configs.TryGetValue(id, out CrisisModelConfig config) ? Build(config) : null;
                _meshes[id] = mesh;
            }

            return mesh;
        }

        private static PropMesh Build(CrisisModelConfig config)
        {
            var shapes = new CrisisShapes();
            foreach (CrisisPieceConfig piece in config.pieces)
            {
                shapes.Add(piece);
            }

            return new PropMesh(shapes.Build(config.id), Matrix4x4.identity);
        }
    }
}
