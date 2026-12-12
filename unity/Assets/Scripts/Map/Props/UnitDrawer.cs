using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class UnitDrawer
    {
        private readonly UnitLibrary _library;
        private readonly PropBatch _batch;
        private readonly PropMesh _shadow = UnitQuads.Shadow();
        private readonly PropMesh _token = UnitQuads.Token();
        private Camera _camera;

        public UnitDrawer(UnitLibrary library, PropBatch batch)
        {
            _library = library;
            _batch = batch;
        }

        public void Draw(PropMover mover, Vector3 position, float yaw)
        {
            _camera = _camera != null ? _camera : Camera.main;
            UnitLook look = mover.Look;
            UnitLodConfig lod = _library.Style.lod;
            float length = look.Model.Length * mover.Scale;
            float pixelWorld = WorldPerPixel(position);
            int index = LodIndex(length / pixelWorld, lod);
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            if (index >= UnitModel.LodCount)
            {
                DrawToken(look, position, pixelWorld * lod.tokenWidthPixels);
                return;
            }

            Material material = _library.Materials.Unit(look.Model, index, look);
            _batch.Add(look.Model.Lod(index), material, Matrix4x4.TRS(position, turn, Vector3.one * mover.Scale));
            DrawShadow(position, turn, length);
        }

        private float WorldPerPixel(Vector3 position)
        {
            float half = _camera.orthographic
                ? _camera.orthographicSize
                : Vector3.Distance(_camera.transform.position, position)
                    * Mathf.Tan(_camera.fieldOfView * Mathf.Deg2Rad * 0.5f);
            return 2f * half / _library.Style.lod.referenceHeight;
        }

        private static int LodIndex(float pixels, UnitLodConfig lod)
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

        private void DrawToken(UnitLook look, Vector3 position, float width)
        {
            Matrix4x4 world = Matrix4x4.TRS(
                position,
                _camera.transform.rotation,
                new Vector3(width, width * UnitQuads.TokenAspect, 1f)
            );
            _batch.Add(_token, _library.Materials.Token(look.Team), world);
        }

        private void DrawShadow(Vector3 position, Quaternion turn, float length)
        {
            UnitShadowConfig shadow = _library.Style.shadow;
            Vector3 offset = turn * new Vector3(shadow.offsetX, 0f, shadow.offsetZ) * length;
            var size = new Vector3(length * shadow.scaleX, 1f, length * shadow.widthRatio * shadow.scaleZ);
            _batch.Add(_shadow, _library.Materials.Shadow, Matrix4x4.TRS(position + offset, turn, size));
        }
    }
}
