using UnityEngine;

namespace GS.Unity.Map
{
    public sealed class HdTile
    {
        public HdTile(Texture2D[] planes)
        {
            Planes = planes;
        }

        public Texture2D[] Planes { get; }
        public int LastUsedFrame { get; set; }

        public void Release()
        {
            for (int i = 0; i < Planes.Length; i++)
            {
                if (Planes[i] != null)
                {
                    Object.Destroy(Planes[i]);
                }
            }
        }
    }
}
