using BarberShop.Communication.Requests;
using BarberShop.Exception;
using FluentValidation;

namespace BarberShop.Application.UseCases.ServiceRequests;

public class ServiceRequestValidator : AbstractValidator<RequestServiceRequestJson>
{
    public ServiceRequestValidator()
    {
        RuleFor(s => s.Title).NotEmpty().WithMessage(ResourceErrorMessages.TITLE_REQUIRED);
        RuleFor(s => s.Date).LessThanOrEqualTo(DateTime.UtcNow).WithMessage(ResourceErrorMessages.SERVICE_DATE_MUST_NOT_BE_LATER_THAN_TODAY);
        RuleFor(s => s.PaymentType).IsInEnum().WithMessage(ResourceErrorMessages.INVALID_PAYMENT_METHOD);
        RuleFor(s => s.Price).GreaterThanOrEqualTo(0).WithMessage(ResourceErrorMessages.PRICE_MUST_BE_GREATER_THAN_OR_EQUAL_TO_ZERO);
    }
}
