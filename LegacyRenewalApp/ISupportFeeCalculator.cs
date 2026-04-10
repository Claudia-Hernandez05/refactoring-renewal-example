namespace LegacyRenewalApp
{
    public interface ISupportFeeCalculator
    {
        decimal Calculate(string normalizedPlanCode, bool includePremiumSupport, out string notes);
    }
}