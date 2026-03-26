using BarberShop.Domain.Enums;
using BarberShop.Domain.Report;

namespace BarberShop.Domain.Extensions;

public static class PaymentMethodExtensions
{
    public static string ToFriendlyString(this PaymentMethod paymentMethod)
    {
        return paymentMethod switch
        {
            PaymentMethod.Cash => ResourceReportGenerationMessages.PAYMENT_METHOD_CASH,
            PaymentMethod.CreditCard => ResourceReportGenerationMessages.PAYMENT_METHOD_CREDIT_CARD,
            PaymentMethod.DebitCard => ResourceReportGenerationMessages.PAYMENT_METHOD_DEBIT_CARD,
            PaymentMethod.Pix => ResourceReportGenerationMessages.PAYMENT_METHOD_PIX,
            PaymentMethod.Other => ResourceReportGenerationMessages.PAYMENT__METHOD_OTHER,
            _ => string.Empty
        };
    }
}
