namespace LegacyRenewalApp
{
    public interface IRenewalNotificationService
    {
        void SendRenewalInvoiceEmail(Customer customer, RenewalInvoice invoice, string normalizedPlanCode);
    }
}