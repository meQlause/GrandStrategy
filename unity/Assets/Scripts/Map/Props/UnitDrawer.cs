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
            float pixelWorld = new LodView(_camera).WorldPerPixel(lod, position);
            int index = lod.IndexFor(length / pixelWorld);
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            PropBody body = index < UnitModel.LodCount ? _library.Body(look, index, mover.IsFree) : default;
            if (!body.IsReady)
            {
                DrawToken(look, position, pixelWorld * lod.tokenWidthPixels);
                return;
            }

            _batch.Add(body.Mesh, body.Material, Matrix4x4.TRS(position, turn, Vector3.one * mover.Scale));
            DrawShadow(position, turn, length);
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
