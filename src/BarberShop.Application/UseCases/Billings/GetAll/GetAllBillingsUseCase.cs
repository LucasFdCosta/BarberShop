using AutoMapper;
using BarberShop.Communication.Requests;
using BarberShop.Communication.Responses;
using BarberShop.Domain.Repositories.Billings;
using BarberShop.Domain.Services;
using BarberShop.Exception.BaseExceptions;

namespace BarberShop.Application.UseCases.Billings.GetAll;

public class GetAllBillingsUseCase : IGetAllBillingsUseCase
{
    private readonly IBillingReadOnlyRepository _repo;
    private readonly IMapper _mapper;
    private readonly ILoggedUser _loggedUser;

    public GetAllBillingsUseCase(IBillingReadOnlyRepository repo, IMapper mapper, ILoggedUser loggedUser)
    {
        _repo = repo;
        _mapper = mapper;
        _loggedUser = loggedUser;
    }

    public async Task<ResponseBillingsJson> Execute(RequestFilterBillingsJson request)
    {
        NormalizeRequest(request);
        Validate(request);

        var loggedUser = await _loggedUser.GetUser();
        var result = await _repo.Filter(new FilterBillingsRequest
        {
            UserId = loggedUser.Id,
            Page = request.Page,
            PageSize = request.PageSize,
            SortBy = request.SortBy.Trim().ToLowerInvariant(),
            OrderAscending = request.SortDirection.Equals("asc", StringComparison.OrdinalIgnoreCase),
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Status = request.Status is null ? null : (Domain.Enums.BillingStatus)request.Status.Value,
            PaymentMethod = request.PaymentMethod is null ? null : (Domain.Enums.PaymentMethod)request.PaymentMethod.Value,
            CustomerName = request.CustomerName,
            BarberName = request.BarberName,
            ServiceName = request.ServiceName
        });

        var totalPages = result.Count == 0
            ? 0
            : (int)Math.Ceiling(result.Count / (double)request.PageSize);

        return new ResponseBillingsJson
        {
            Count = result.Count,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalPages = totalPages,
            HasNextPage = request.Page < totalPages,
            HasPreviousPage = request.Page > 1,
            Billings = _mapper.Map<List<ResponseShortBillingJson>>(result.Billings)
        };
    }

    private static void NormalizeRequest(RequestFilterBillingsJson request)
    {
        request.SortBy = string.IsNullOrWhiteSpace(request.SortBy) ? "id" : request.SortBy.Trim();
        request.SortDirection = string.IsNullOrWhiteSpace(request.SortDirection) ? "desc" : request.SortDirection.Trim();
        request.CustomerName = NormalizeString(request.CustomerName);
        request.BarberName = NormalizeString(request.BarberName);
        request.ServiceName = NormalizeString(request.ServiceName);
    }

    private static string NormalizeString(string value)
    {
        return string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim();
    }

    private static void Validate(RequestFilterBillingsJson request)
    {
        var result = new GetAllBillingsValidator().Validate(request);

        if (!result.IsValid)
        {
            var errorMessages = result.Errors.Select(error => error.ErrorMessage).ToList();
            throw new ErrorOnValidationException(errorMessages);
        }
    }
}
