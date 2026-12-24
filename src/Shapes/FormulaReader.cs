using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace GS.Shapes
{
    internal sealed class FormulaReader
    {
        private readonly string _text;
        private int _at;

        private FormulaReader(string text)
        {
            _text = text;
        }

        public static Formula Read(string text)
        {
            var reader = new FormulaReader(text);
            Func<ShapeScope, float> body = reader.Comparison();
            reader.Skip();
            return reader._at == text.Length
                ? new Formula(body)
                : throw new InvalidDataException("formula '" + text + "' stops at " + reader._at);
        }

        private Func<ShapeScope, float> Comparison()
        {
            Func<ShapeScope, float> left = Sum();
            Skip();
            if (Take('<'))
            {
                Func<ShapeScope, float> right = Sum();
                return scope => left(scope) < right(scope) ? 1f : 0f;
            }

            if (Take('>'))
            {
                Func<ShapeScope, float> right = Sum();
                return scope => left(scope) > right(scope) ? 1f : 0f;
            }

            return left;
        }

        private Func<ShapeScope, float> Sum()
        {
            Func<ShapeScope, float> total = Product();
            while (true)
            {
                Skip();
                Func<ShapeScope, float> left = total;
                if (Take('+'))
                {
                    Func<ShapeScope, float> right = Product();
                    total = scope => left(scope) + right(scope);
                }
                else if (Take('-'))
                {
                    Func<ShapeScope, float> right = Product();
                    total = scope => left(scope) - right(scope);
                }
                else
                {
                    return total;
                }
            }
        }

        private Func<ShapeScope, float> Product()
        {
            Func<ShapeScope, float> total = Factor();
            while (true)
            {
                Skip();
                Func<ShapeScope, float> left = total;
                if (Take('*'))
                {
                    Func<ShapeScope, float> right = Factor();
                    total = scope => left(scope) * right(scope);
                }
                else if (Take('/'))
                {
                    Func<ShapeScope, float> right = Factor();
                    total = scope => left(scope) / right(scope);
                }
                else
                {
                    return total;
                }
            }
        }

        private Func<ShapeScope, float> Factor()
        {
            Skip();
            if (Take('-'))
            {
                Func<ShapeScope, float> inner = Factor();
                return scope => -inner(scope);
            }

            if (Take('('))
            {
                Func<ShapeScope, float> inner = Comparison();
                Expect(')');
                return inner;
            }

            return _at < _text.Length && char.IsLetter(_text[_at]) ? Named() : Number();
        }

        private Func<ShapeScope, float> Number()
        {
            int start = _at;
            while (_at < _text.Length && (char.IsDigit(_text[_at]) || _text[_at] == '.'))
            {
                _at++;
            }

            string digits = _text.Substring(start, _at - start);
            return float.TryParse(digits, NumberStyles.Float, CultureInfo.InvariantCulture, out float value)
                ? (Func<ShapeScope, float>)(scope => value)
                : throw new InvalidDataException("formula '" + _text + "' needs a number at " + start);
        }

        private Func<ShapeScope, float> Named()
        {
            int start = _at;
            while (_at < _text.Length && (char.IsLetterOrDigit(_text[_at]) || _text[_at] == '_'))
            {
                _at++;
            }

            string name = _text.Substring(start, _at - start);
            Skip();
            if (!Take('('))
            {
                return scope => scope.Read(name);
            }

            var inputs = new List<Func<ShapeScope, float>> { Comparison() };
            Skip();
            while (Take(','))
            {
                inputs.Add(Comparison());
                Skip();
            }

            Expect(')');
            return FormulaFunctions.Call(name, inputs);
        }

        private void Skip()
        {
            while (_at < _text.Length && _text[_at] == ' ')
            {
                _at++;
            }
        }

        private bool Take(char symbol)
        {
            bool isThere = _at < _text.Length && _text[_at] == symbol;
            _at += isThere ? 1 : 0;
            return isThere;
        }

        private void Expect(char symbol)
        {
            Skip();
            if (!Take(symbol))
            {
                throw new InvalidDataException("formula '" + _text + "' misses '" + symbol + "'");
            }
        }
    }
}
