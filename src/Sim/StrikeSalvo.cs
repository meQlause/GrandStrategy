namespace GS.Sim
{
    internal readonly struct StrikeSalvo
    {
        public StrikeSalvo(double count, double speed, double weeks)
        {
            Count = count;
            Speed = speed;
            Weeks = weeks;
        }

        public double Count { get; }

        public double Speed { get; }

        public double Weeks { get; }
    }
}
