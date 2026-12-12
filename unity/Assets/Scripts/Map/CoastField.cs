using UnityEngine;

namespace GS.Unity.Map
{
    public sealed class CoastField
    {
        private readonly byte[] _values;
        private readonly int _width;
        private readonly int _height;
        private readonly float _range;

        public CoastField(Texture2D texture, float rangeUnits)
        {
            _range = rangeUnits;
            if (texture == null || !texture.isReadable)
            {
                _width = 1;
                _height = 1;
                _values = new byte[] { byte.MaxValue };
                return;
            }

            _width = texture.width;
            _height = texture.height;
            _values =
                texture.format == TextureFormat.R8 ? texture.GetRawTextureData<byte>().ToArray() : Extract(texture);
        }

        private static byte[] Extract(Texture2D texture)
        {
            Color32[] pixels = texture.GetPixels32();
            var values = new byte[pixels.Length];
            for (int index = 0; index < pixels.Length; index++)
            {
                values[index] = pixels[index].r;
            }

            return values;
        }

        public float DistanceAt(float worldX, float worldZ)
        {
            float px = Mathf.Clamp((worldX / WorldMap25D.MapWidth + 0.5f) * _width - 0.5f, 0f, _width - 1f);
            float py = Mathf.Clamp((worldZ / WorldMap25D.MapHeight + 0.5f) * _height - 0.5f, 0f, _height - 1f);
            int x0 = (int)px;
            int y0 = (int)py;
            int x1 = Mathf.Min(x0 + 1, _width - 1);
            int y1 = Mathf.Min(y0 + 1, _height - 1);
            float fx = px - x0;
            float low = Mathf.Lerp(Texel(x0, y0), Texel(x1, y0), fx);
            float high = Mathf.Lerp(Texel(x0, y1), Texel(x1, y1), fx);
            float encoded = Mathf.Lerp(low, high, py - y0) / byte.MaxValue;
            return (encoded * 2f - 1f) * _range;
        }

        private float Texel(int x, int y)
        {
            return _values[y * _width + x];
        }
    }
}
