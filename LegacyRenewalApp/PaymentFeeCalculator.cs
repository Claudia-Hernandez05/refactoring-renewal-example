using System;

namespace LegacyRenewalApp
{
    public class PaymentFeeCalculator : IPaymentFeeCalculator
    {
        public decimal Calculate(string normalizedPaymentMethod, decimal amountBase, out string notes)
        {
            notes = string.Empty;

            if (normalizedPaymentMethod == "CARD")
            {
                notes = "card payment fee; ";
                return amountBase * 0.02m;
            }

            if (normalizedPaymentMethod == "BANK_TRANSFER")
            {
                notes = "bank transfer fee; ";
                return amountBase * 0.01m;
            }

            if (normalizedPaymentMethod == "PAYPAL")
            {
                notes = "paypal fee; ";
                return amountBase * 0.035m;
            }

            if (normalizedPaymentMethod == "INVOICE")
            {
                notes = "invoice payment; ";
                return 0m;
            }

            throw new ArgumentException("Unsupported payment method");
        }
    }
}