using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json.Linq;

namespace GS.Shapes
{
    public sealed class ShapeCatalog
    {
        private readonly Dictionary<string, Blueprint> _blueprints = new Dictionary<string, Blueprint>();

        public IReadOnlyCollection<string> Names => _blueprints.Keys;

        public void Add(string json)
        {
            var reader = new BlueprintReader(this);
            foreach (JProperty item in JObject.Parse(json).Properties())
            {
                _blueprints[item.Name] = reader.Read(item.Name, (JObject)item.Value);
            }
        }

        public ShapeMesh Build(string name, IReadOnlyDictionary<string, float> inputs, ShapeRequest request)
        {
            ShapeRequest wanted = request ?? throw new ArgumentNullException(nameof(request));
            var writer = new MeshWriter();
            Find(name).Build(new ShapeBrush(new ShapeScope(inputs, wanted.Seed), wanted.Detail, writer));
            return writer.Finish(wanted.Budget);
        }

        internal Blueprint Find(string name)
        {
            return _blueprints.TryGetValue(name, out Blueprint? blueprint)
                ? blueprint
                : throw new InvalidDataException("unknown shape '" + name + "'");
        }
    }
}
