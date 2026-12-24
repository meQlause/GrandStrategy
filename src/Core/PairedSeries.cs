using System;
using System.Collections;
using System.Collections.Generic;

namespace GS.Core
{
    public sealed class PairedSeries<TPoint> : IReadOnlyList<TPoint>
    {
        private readonly Func<long, double, TPoint> _shape;
        private readonly SeriesBlock _block;
        private readonly int _first;

        public PairedSeries(Func<long, double, TPoint> shape)
        {
            _shape = shape;
            _block = new SeriesBlock(0);
        }

        private PairedSeries(Func<long, double, TPoint> shape, SeriesBlock block, int first, int count)
        {
            _shape = shape;
            _block = block;
            _first = first;
            Count = count;
        }

        public int Count { get; }

        public TPoint this[int index] =>
            index >= 0 && index < Count
                ? _shape(_block.Times[_first + index], _block.Values[_first + index])
                : throw new ArgumentOutOfRangeException(nameof(index));

        public PairedSeries<TPoint> With(long time, double value)
        {
            if (!_block.TryClaim(_first + Count))
            {
                SeriesBlock roomy = _block.CopyWithRoom(_first, Count);
                return new PairedSeries<TPoint>(_shape, roomy, 0, Count).With(time, value);
            }

            _block.Times[_first + Count] = checked((int)time);
            _block.Values[_first + Count] = value;
            return new PairedSeries<TPoint>(_shape, _block, _first, Count + 1);
        }

        public PairedSeries<TPoint> Skip(int count) =>
            new PairedSeries<TPoint>(_shape, _block, _first + count, Count - count);

        public IEnumerator<TPoint> GetEnumerator()
        {
            for (int index = 0; index < Count; index++)
            {
                yield return this[index];
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
