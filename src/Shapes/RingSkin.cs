using System.Collections.Generic;
using System.Numerics;

namespace GS.Shapes
{
    internal static class RingSkin
    {
        public static void Build(ShapeBrush brush, IReadOnlyList<List<Vector3>> rings, bool isLoop, float smoothCosine)
        {
            for (int index = 1; index < rings.Count; index++)
            {
                brush.Soup.Strip(rings[index - 1], rings[index], true, brush.Skin);
            }

            if (isLoop)
            {
                brush.Soup.Strip(rings[rings.Count - 1], rings[0], true, brush.Skin);
            }
            else
            {
                brush.Soup.Fan(rings[0], false, brush.Skin);
                brush.Soup.Fan(rings[rings.Count - 1], true, brush.Skin);
            }

            brush.Commit(smoothCosine);
        }
    }
}
