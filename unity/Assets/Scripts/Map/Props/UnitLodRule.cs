using UnityEngine;

namespace GS.Unity.Map
{
    internal readonly struct LodView
    {
        private readonly Vector3 _eye;
        private readonly float _orthographicHalf;
        private readonly float _halfPerDistance;

        public LodView(Camera camera)
        {
            _eye = camera.transform.position;
            _orthographicHalf = camera.orthographic ? camera.orthographicSize : 0f;
            _halfPerDistance = Mathf.Tan(camera.fieldOfView * Mathf.Deg2Rad * 0.5f);
        }

        public float WorldPerPixel(UnitLodConfig lod, Vector3 position)
        {
            float half =
                _orthographicHalf > 0f ? _orthographicHalf : Vector3.Distance(_eye, position) * _halfPerDistance;
            return 2f * half / lod.referenceHeight;
        }
    }

    internal static class UnitLodRule
    {
        public static int IndexFor(this UnitLodConfig lod, float pixels)
        {
            if (pixels >= lod.lod0Pixels)
            {
                return 0;
            }

            if (pixels >= lod.lod1Pixels)
            {
                return 1;
            }

            return pixels >= lod.lod2Pixels ? 2 : UnitModel.LodCount;
        }
    }
}
