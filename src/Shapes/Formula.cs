using System;

namespace GS.Shapes
{
    internal sealed class Formula
    {
        private readonly Func<ShapeScope, float> _body;
        private readonly bool _isFixed;
        private readonly float _value;

        public Formula(float value)
        {
            _value = value;
            _isFixed = true;
            _body = scope => value;
        }

        public Formula(Func<ShapeScope, float> body)
        {
            _body = body;
        }

        public float Read(ShapeScope scope) => _isFixed ? _value : _body(scope);
    }
}
