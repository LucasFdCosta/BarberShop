using BarberShop.Communication.Requests;
using BarberShop.Exception;
using FluentValidation;

namespace BarberShop.Application.UseCases.Billings.GetAll;

public class GetAllBillingsValidator : AbstractValidator<RequestFilterBillingsJson>
{
    internal static readonly string[] AllowedSortFields =
    [
        "id",
        "date",
        "barbername",
        "customername",
        "servicename",
        "price",
        "paymentmethod",
        "status",
        "createdat",
        "updatedat"
    ];

    public GetAllBillingsValidator()
    {
        RuleFor(request => request.Page)
            .GreaterThanOrEqualTo(1)
            .WithMessage(ResourceErrorMessages.INVALID_BILLINGS_PAGE);

        RuleFor(request => request.PageSize)
            .GreaterThanOrEqualTo(1)
            .LessThanOrEqualTo(50)
            .WithMessage(ResourceErrorMessages.INVALID_BILLINGS_PAGE_SIZE);

        RuleFor(request => request.SortBy)
            .Must(sortBy => AllowedSortFields.Contains(sortBy.Trim().ToLowerInvariant()))
            .WithMessage(ResourceErrorMessages.INVALID_BILLINGS_SORT_BY);

        RuleFor(request => request.SortDirection)
            .Must(direction =>
            {
                var normalizedDirection = direction.Trim().ToLowerInvariant();
                return normalizedDirection is "asc" or "desc";
            })
            .WithMessage(ResourceErrorMessages.INVALID_BILLINGS_SORT_DIRECTION);

        RuleFor(request => request)
            .Must(request => request.StartDate is null || request.EndDate is null || request.StartDate <= request.EndDate)
            .WithMessage(ResourceErrorMessages.INVALID_BILLINGS_DATE_RANGE);

        RuleFor(request => request.Status)
            .IsInEnum()
            .When(request => request.Status.HasValue)
            .WithMessage(ResourceErrorMessages.INVALID_STATUS);

        RuleFor(request => request.PaymentMethod)
            .IsInEnum()
            .When(request => request.PaymentMethod.HasValue)
            .WithMessage(ResourceErrorMessages.INVALID_PAYMENT_METHOD);
    }
}
