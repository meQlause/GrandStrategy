using System;

namespace GS.Economy
{
    public sealed class PayStress
    {
        public PayStress(double promised, double paid, double unpaid, double revenue)
        {
            double missing = Math.Max(0.0, promised - paid);
            ShortPay = promised > 0.0 ? missing / promised : 0.0;
            BrokenShare = Share(missing, revenue);
            UnpaidShare = Share(unpaid, revenue);
        }

        public static PayStress None { get; } = new PayStress(0.0, 0.0, 0.0, 0.0);

        public double ShortPay { get; }

        public double BrokenShare { get; }

        public double UnpaidShare { get; }

        private static double Share(double amount, double revenue)
        {
            if (amount <= 0.0)
            {
                return 0.0;
            }

            return revenue > 0.0 ? amount / revenue : 1.0;
        }
    }
}
