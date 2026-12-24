using System.Collections.Generic;
using GS.Shapes;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class ForgeTools
    {
        private const string ShapeFolder = "Map/Shapes";
        private const string LogoFolder = "Map/TechLooks";

        private readonly List<string> _shapes = new List<string>();
        private readonly List<KeyValuePair<string, string>> _logos = new List<KeyValuePair<string, string>>();
        private readonly object _gate = new object();
        private ShapeCatalog _catalog;
        private LogoBook _book;

        public static ForgeTools Load()
        {
            var tools = new ForgeTools();
            foreach (TextAsset asset in Resources.LoadAll<TextAsset>(ShapeFolder))
            {
                tools._shapes.Add(asset.text);
                Resources.UnloadAsset(asset);
            }

            foreach (TextAsset asset in Resources.LoadAll<TextAsset>(LogoFolder))
            {
                tools._logos.Add(new KeyValuePair<string, string>(asset.name, asset.text));
                Resources.UnloadAsset(asset);
            }

            return tools;
        }

        public ShapeCatalog Catalog()
        {
            lock (_gate)
            {
                if (_catalog == null)
                {
                    var catalog = new ShapeCatalog();
                    _shapes.ForEach(catalog.Add);
                    _shapes.Clear();
                    _catalog = catalog;
                }

                return _catalog;
            }
        }

        public LogoBook Logos()
        {
            lock (_gate)
            {
                if (_book == null)
                {
                    var book = new LogoBook();
                    _logos.ForEach(item => book.Add(item.Key, item.Value));
                    _logos.Clear();
                    _book = book;
                }

                return _book;
            }
        }
    }
}
