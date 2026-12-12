namespace GS.Core
{
    public sealed class EspionageOutcome
    {
        public EspionageOutcome(double success, double detect, bool succeeded = false, bool detected = false)
        {
            SuccessChance = success;
            DetectChance = detect;
            Succeeded = succeeded;
            Detected = detected;
        }

        public double SuccessChance { get; }

        public double DetectChance { get; }

        public bool Succeeded { get; }

        public bool Detected { get; }
    }
}
