using System;

namespace GS.Research
{
    public sealed class TechState
    {
        private readonly byte[] _known;
        private readonly byte[] _design;
        private readonly byte[] _focus;
        private readonly double[] _bank;
        private readonly int[] _target;
        private readonly double[] _luck;
        private readonly double[] _share;
        private readonly double[] _points;
        private readonly double[] _start;

        public TechState(TechTree tree, int channels)
        {
            TechTree source = tree ?? throw new ArgumentNullException(nameof(tree));
            _known = new byte[source.Nodes.Count];
            _design = new byte[source.Nodes.Count];
            _focus = new byte[source.Branches.Count];
            _bank = new double[source.Branches.Count];
            _target = new int[source.Branches.Count];
            _luck = new double[source.Branches.Count];
            _share = new double[source.Branches.Count];
            Array.Fill(_share, 1.0);
            _points = new double[channels];
            _start = new double[channels];
            Array.Fill(_focus, (byte)TechFocus.Normal);
            Array.Fill(_target, -1);
        }

        private TechState(TechState source)
        {
            _known = (byte[])source._known.Clone();
            _design = (byte[])source._design.Clone();
            _focus = (byte[])source._focus.Clone();
            _bank = (double[])source._bank.Clone();
            _target = (int[])source._target.Clone();
            _luck = (double[])source._luck.Clone();
            _share = (double[])source._share.Clone();
            PlanYear = source.PlanYear;
            _points = (double[])source._points.Clone();
            _start = source._start;
            Goal = source.Goal;
            Total = source.Total;
            KnownCount = source.KnownCount;
            Speed = source.Speed;
            IsDirty = source.IsDirty;
        }

        public int Goal { get; set; } = -1;

        public int PlanYear { get; set; } = -1;

        public double Total { get; private set; }

        public int KnownCount { get; private set; }

        public int Size => _known.Length;

        public double Speed { get; set; }

        public bool IsDirty { get; set; } = true;

        public TechState Clone() => new TechState(this);

        public bool Knows(int index) => _known[index] > 0;

        public int DesignOf(int index) => (_known[index] > 0 ? _known[index] : _design[index]) - 1;

        public void Plan(int index, int direction) => _design[index] = (byte)(direction + 1);

        public void Learn(int index, int direction)
        {
            KnownCount += _known[index] == 0 ? 1 : 0;
            _known[index] = (byte)(direction + 1);
            PlanYear = -1;
            IsDirty = true;
        }

        public TechFocus FocusOf(int branch) => (TechFocus)_focus[branch];

        public void SetFocus(int branch, TechFocus focus)
        {
            _focus[branch] = (byte)focus;
            PlanYear = -1;
        }

        public double Share(int branch) => _share[branch];

        public void SetShare(int branch, double share) => _share[branch] = share;

        public double Bank(int branch) => _bank[branch];

        public void SetBank(int branch, double amount) => _bank[branch] = amount;

        public int Target(int branch) => _target[branch];

        public void SetTarget(int branch, int index)
        {
            _luck[branch] = _target[branch] == index ? _luck[branch] : 0.0;
            _target[branch] = index;
        }

        public double Luck(int branch) => _luck[branch];

        public void SetLuck(int branch, double factor) => _luck[branch] = factor;

        public double Points(int channel) => _points[channel];

        public double Gained(int channel) => _points[channel] - _start[channel];

        public void AddPoints(int channel, double amount) => _points[channel] += amount;

        public void AddTotal(double amount) => Total += amount;

        public void MarkStart() => Array.Copy(_points, _start, _points.Length);

        public void TakeStart(TechState parent)
        {
            Array.Copy((parent ?? throw new ArgumentNullException(nameof(parent)))._start, _start, _start.Length);
        }
    }
}
