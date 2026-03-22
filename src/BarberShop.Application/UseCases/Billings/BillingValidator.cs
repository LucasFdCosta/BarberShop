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
            .NotEmpty().WithMessage(ResourceErrorMessages.BARBER_NAME_REQUIRED)
            .Length(2, 80).WithMessage(ResourceErrorMessages.BARBER_NAME_MUST_BE_BETWEEN_2_AND_80_CHARACTERS);

        RuleFor(b => b.CustomerName)
            .NotEmpty().WithMessage(ResourceErrorMessages.CUSTOMER_NAME_REQUIRED)
            .Length(2, 120).WithMessage(ResourceErrorMessages.CUSTOMER_NAME_MUST_HAVE_BETWEEN_2_AND_120_CHARACTERS);

        RuleFor(b => b.ServiceName)
            .NotEmpty().WithMessage(ResourceErrorMessages.SERVICE_NAME_REQUIRED)
            .Length(2, 120).WithMessage(ResourceErrorMessages.SERVICE_NAME_MUST_HAVE_BETWEEN_2_AND_120_CHARACTERS);

        RuleFor(b => b.PaymentMethod)
            .IsInEnum().WithMessage(ResourceErrorMessages.INVALID_PAYMENT_METHOD);

        RuleFor(b => b.Status)
            .IsInEnum().WithMessage(ResourceErrorMessages.INVALID_STATUS);

        RuleFor(b => b.Price)
            .Equal(0)
            .When(b => b.Status == BillingStatus.Canceled)
            .WithMessage(ResourceErrorMessages.CANCELED_BILLING_PRICE_MUST_BE_ZERO);

        RuleFor(b => b.Price)
            .GreaterThanOrEqualTo(0)
            .When(b => b.Status != BillingStatus.Canceled)
            .WithMessage(ResourceErrorMessages.PRICE_MUST_BE_GREATER_THAN_OR_EQUAL_TO_ZERO);

        RuleFor(b => b.Notes)
            .MaximumLength(500)
            .When(b => b.Notes is not null)
            .WithMessage(ResourceErrorMessages.NOTES_MUST_CONTAIN_NO_MORE_THAN_500_CHARACTERS);
    }
}
