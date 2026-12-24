using System.Collections.Generic;
using GS.Shapes;
using GS.Unity.Map;
using UnityEngine;
using UnityEngine.UI;

namespace GS.Unity.UI
{
    internal sealed class TechLogo : ForgeJob
    {
        private const int Size = 96;

        private readonly HashSet<Image> _targets = new HashSet<Image>();
        private readonly string _techId;
        private byte[] _pixels;
        private Texture2D _texture;
        private Sprite _sprite;

        public TechLogo(string techId)
        {
            _techId = techId;
        }

        public bool IsIdle
        {
            get
            {
                _targets.RemoveWhere(target => target == null);
                return _sprite != null && _targets.Count == 0;
            }
        }

        public override void Work(ForgeTools tools)
        {
            LogoLook look = tools.Logos().Find(_techId);
            _pixels = look?.Paint(tools.Catalog(), Size);
        }

        public override void Finish()
        {
            if (_pixels == null)
            {
                return;
            }

            _texture = new Texture2D(Size, Size, TextureFormat.RGBA32, true) { name = _techId };
            _texture.SetPixelData(_pixels, 0);
            _texture.Apply(true, true);
            _pixels = null;
            _sprite = Sprite.Create(_texture, new Rect(0f, 0f, Size, Size), Vector2.one * 0.5f);
            foreach (Image target in _targets)
            {
                Place(target);
            }
        }

        public void Join(Image target)
        {
            _targets.Add(target);
            Place(target);
        }

        public void Leave(Image target) => _targets.Remove(target);

        public void Release()
        {
            Object.Destroy(_sprite);
            Object.Destroy(_texture);
        }

        private void Place(Image target)
        {
            if (_sprite != null && target != null)
            {
                target.sprite = _sprite;
                target.preserveAspect = true;
            }
        }
    }
}
