using BarberShop.Communication.Enums;
using BarberShop.Communication.Requests;
using BarberShop.Exception;
using FluentValidation;

namespace BarberShop.Application.UseCases.Billings;

public class BillingValidator : AbstractValidator<RequestBillingJson>
{
    public BillingValidator()
    {
        RuleFor(b => b.Date)
            .Must(date => date <= DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage(ResourceErrorMessages.BILLING_MUST_NOT_BE_LATER_THAN_TODAY);

        RuleFor(b => b.BarberName)
            .NotEmpty().WithMessage("The 'barberName' is required.")
            .Length(2, 80).WithMessage("The 'barberName' must be between 2 and 80 characters.");

        RuleFor(b => b.CustomerName)
            .NotEmpty().WithMessage("The 'customerName' is required.")
            .Length(2, 120).WithMessage("The 'customerName' must be between 2 and 120 characters.");

        RuleFor(b => b.ServiceName)
            .NotEmpty().WithMessage("The 'serviceName' is required.")
            .Length(2, 120).WithMessage("The 'serviceName' must be between 2 and 120 characters.");

        RuleFor(b => b.PaymentMethod)
            .IsInEnum().WithMessage(ResourceErrorMessages.INVALID_PAYMENT_METHOD);

        RuleFor(b => b.Status)
            .IsInEnum().WithMessage("Invalid billing status.");

        RuleFor(b => b.Price)
            .GreaterThanOrEqualTo(0)
            .When(b => b.Status != BillingStatus.Canceled)
            .WithMessage(ResourceErrorMessages.PRICE_MUST_BE_GREATER_THAN_OR_EQUAL_TO_ZERO);

        RuleFor(b => b.Notes)
            .MaximumLength(500)
            .When(b => b.Notes is not null)
            .WithMessage("The 'notes' must be at most 500 characters.");
    }
}
