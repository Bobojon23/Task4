using System;

namespace LegacyRenewalApp
{
    public class RenewalInvoiceFactory
    {
        public RenewalInvoice Create(
            Customer customer,
            string normalizedPlanCode,
            string normalizedPaymentMethod,
            int seatCount,
            RenewalPricingResult pricing)
        {
            return new RenewalInvoice
            {
                InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{customer.Id}-{normalizedPlanCode}",
                CustomerName = customer.FullName,
                PlanCode = normalizedPlanCode,
                PaymentMethod = normalizedPaymentMethod,
                SeatCount = seatCount,
                BaseAmount = Round(pricing.BaseAmount),
                DiscountAmount = Round(pricing.DiscountAmount),
                SupportFee = Round(pricing.SupportFee),
                PaymentFee = Round(pricing.PaymentFee),
                TaxAmount = Round(pricing.TaxAmount),
                FinalAmount = Round(pricing.FinalAmount),
                Notes = pricing.Notes,
                GeneratedAt = DateTime.UtcNow
            };
        }

        private decimal Round(decimal value)
        {
            return Math.Round(value, 2, MidpointRounding.AwayFromZero);
        }
    }
}
