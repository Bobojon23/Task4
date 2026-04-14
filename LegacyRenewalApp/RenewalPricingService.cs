using System;
using System.Collections.Generic;

namespace LegacyRenewalApp
{
    public class RenewalPricingService
    {
        public RenewalPricingResult Calculate(
            Customer customer,
            SubscriptionPlan plan,
            int seatCount,
            string normalizedPlanCode,
            string normalizedPaymentMethod,
            bool includePremiumSupport,
            bool useLoyaltyPoints)
        {
            var notes = new List<string>();

            decimal baseAmount = CalculateBaseAmount(plan, seatCount);
            decimal discountAmount = CalculateDiscount(customer, plan, seatCount, baseAmount, useLoyaltyPoints, notes);
            decimal subtotalAfterDiscount = ApplyMinimumSubtotal(baseAmount - discountAmount, notes);
            decimal supportFee = CalculateSupportFee(includePremiumSupport, normalizedPlanCode, notes);
            decimal paymentFee = CalculatePaymentFee(normalizedPaymentMethod, subtotalAfterDiscount, supportFee, notes);
            decimal taxAmount = CalculateTax(customer.Country, subtotalAfterDiscount + supportFee + paymentFee);
            decimal finalAmount = ApplyMinimumFinalAmount(subtotalAfterDiscount + supportFee + paymentFee + taxAmount, notes);

            return new RenewalPricingResult
            {
                BaseAmount = baseAmount,
                DiscountAmount = discountAmount,
                SupportFee = supportFee,
                PaymentFee = paymentFee,
                TaxAmount = taxAmount,
                FinalAmount = finalAmount,
                Notes = BuildNotes(notes)
            };
        }

        private decimal CalculateBaseAmount(SubscriptionPlan plan, int seatCount)
        {
            return (plan.MonthlyPricePerSeat * seatCount * 12m) + plan.SetupFee;
        }

        private decimal CalculateDiscount(
            Customer customer,
            SubscriptionPlan plan,
            int seatCount,
            decimal baseAmount,
            bool useLoyaltyPoints,
            List<string> notes)
        {
            decimal discountAmount = 0m;

            discountAmount += CalculateSegmentDiscount(customer, plan, baseAmount, notes);
            discountAmount += CalculateLoyaltyDiscount(customer, baseAmount, notes);
            discountAmount += CalculateSeatDiscount(seatCount, baseAmount, notes);
            discountAmount += CalculatePointsDiscount(customer, useLoyaltyPoints, notes);

            return discountAmount;
        }

        private decimal CalculateSegmentDiscount(Customer customer, SubscriptionPlan plan, decimal baseAmount, List<string> notes)
        {
            if (customer.Segment == "Silver")
            {
                notes.Add("silver discount");
                return baseAmount * 0.05m;
            }

            if (customer.Segment == "Gold")
            {
                notes.Add("gold discount");
                return baseAmount * 0.10m;
            }

            if (customer.Segment == "Platinum")
            {
                notes.Add("platinum discount");
                return baseAmount * 0.15m;
            }

            if (customer.Segment == "Education" && plan.IsEducationEligible)
            {
                notes.Add("education discount");
                return baseAmount * 0.20m;
            }

            return 0m;
        }

        private decimal CalculateLoyaltyDiscount(Customer customer, decimal baseAmount, List<string> notes)
        {
            if (customer.YearsWithCompany >= 5)
            {
                notes.Add("long-term loyalty discount");
                return baseAmount * 0.07m;
            }

            if (customer.YearsWithCompany >= 2)
            {
                notes.Add("basic loyalty discount");
                return baseAmount * 0.03m;
            }

            return 0m;
        }

        private decimal CalculateSeatDiscount(int seatCount, decimal baseAmount, List<string> notes)
        {
            if (seatCount >= 50)
            {
                notes.Add("large team discount");
                return baseAmount * 0.12m;
            }

            if (seatCount >= 20)
            {
                notes.Add("medium team discount");
                return baseAmount * 0.08m;
            }

            if (seatCount >= 10)
            {
                notes.Add("small team discount");
                return baseAmount * 0.04m;
            }

            return 0m;
        }

        private decimal CalculatePointsDiscount(Customer customer, bool useLoyaltyPoints, List<string> notes)
        {
            if (!useLoyaltyPoints || customer.LoyaltyPoints <= 0)
            {
                return 0m;
            }

            int pointsToUse = Math.Min(customer.LoyaltyPoints, 200);
            notes.Add($"loyalty points used: {pointsToUse}");
            return pointsToUse;
        }

        private decimal ApplyMinimumSubtotal(decimal subtotalAfterDiscount, List<string> notes)
        {
            if (subtotalAfterDiscount < 300m)
            {
                notes.Add("minimum discounted subtotal applied");
                return 300m;
            }

            return subtotalAfterDiscount;
        }

        private decimal CalculateSupportFee(bool includePremiumSupport, string normalizedPlanCode, List<string> notes)
        {
            if (!includePremiumSupport)
            {
                return 0m;
            }

            notes.Add("premium support included");

            if (normalizedPlanCode == "START")
            {
                return 250m;
            }

            if (normalizedPlanCode == "PRO")
            {
                return 400m;
            }

            if (normalizedPlanCode == "ENTERPRISE")
            {
                return 700m;
            }

            return 0m;
        }

        private decimal CalculatePaymentFee(string normalizedPaymentMethod, decimal subtotalAfterDiscount, decimal supportFee, List<string> notes)
        {
            decimal feeBase = subtotalAfterDiscount + supportFee;

            if (normalizedPaymentMethod == "CARD")
            {
                notes.Add("card payment fee");
                return feeBase * 0.02m;
            }

            if (normalizedPaymentMethod == "BANK_TRANSFER")
            {
                notes.Add("bank transfer fee");
                return feeBase * 0.01m;
            }

            if (normalizedPaymentMethod == "PAYPAL")
            {
                notes.Add("paypal fee");
                return feeBase * 0.035m;
            }

            if (normalizedPaymentMethod == "INVOICE")
            {
                notes.Add("invoice payment");
                return 0m;
            }

            throw new ArgumentException("Unsupported payment method");
        }

        private decimal CalculateTax(string country, decimal taxBase)
        {
            decimal taxRate = 0.20m;

            if (country == "Poland")
            {
                taxRate = 0.23m;
            }
            else if (country == "Germany")
            {
                taxRate = 0.19m;
            }
            else if (country == "Czech Republic")
            {
                taxRate = 0.21m;
            }
            else if (country == "Norway")
            {
                taxRate = 0.25m;
            }

            return taxBase * taxRate;
        }

        private decimal ApplyMinimumFinalAmount(decimal finalAmount, List<string> notes)
        {
            if (finalAmount < 500m)
            {
                notes.Add("minimum invoice amount applied");
                return 500m;
            }

            return finalAmount;
        }

        private string BuildNotes(List<string> notes)
        {
            if (notes.Count == 0)
            {
                return string.Empty;
            }

            return string.Join("; ", notes) + ";";
        }
    }
}
