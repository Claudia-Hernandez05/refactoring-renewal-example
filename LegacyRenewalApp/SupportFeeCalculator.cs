namespace LegacyRenewalApp
{
    public class SupportFeeCalculator : ISupportFeeCalculator
    {
        public decimal Calculate(string normalizedPlanCode, bool includePremiumSupport, out string notes)
        {
            notes = string.Empty;

            if (!includePremiumSupport)
            {
                return 0m;
            }

            decimal supportFee = 0m;

            if (normalizedPlanCode == "START")
            {
                supportFee = 250m;
            }
            else if (normalizedPlanCode == "PRO")
            {
                supportFee = 400m;
            }
            else if (normalizedPlanCode == "ENTERPRISE")
            {
                supportFee = 700m;
            }

            notes = "premium support included; ";
            return supportFee;
        }
    }
}