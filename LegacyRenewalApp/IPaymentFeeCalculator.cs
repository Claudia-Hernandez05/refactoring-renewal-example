namespace LegacyRenewalApp
{
    public interface IPaymentFeeCalculator
    {
        decimal Calculate(string normalizedPaymentMethod, decimal amountBase, out string notes);
    }
}