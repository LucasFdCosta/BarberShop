using AutoMapper;
using BarberShop.Communication.Requests;
using BarberShop.Communication.Responses;
using BarberShop.Domain.Entities;
using BarberShop.Domain.Repositories;
using BarberShop.Domain.Repositories.Billings;
using BarberShop.Domain.Services;
using BarberShop.Exception.BaseExceptions;

namespace BarberShop.Application.UseCases.Billings.Register;

public class RegisterBillingUseCase : IRegisterBillingUseCase
{
    private readonly IBillingWriteOnlyRepository _repo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILoggedUser _loggedUser;

    public RegisterBillingUseCase(IBillingWriteOnlyRepository repo, IUnitOfWork unitOfWork, IMapper mapper, ILoggedUser loggedUser)
    {
        _repo = repo;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _loggedUser = loggedUser;
    }

    public async Task<ResponseRegisteredBillingJson> Execute(RequestBillingJson request)
    {
        Validate(request);

        var loggedUser = await _loggedUser.GetUser();
        var now = DateTime.UtcNow;

        var billing = _mapper.Map<Billing>(request);
        billing.Id = Guid.NewGuid();
        billing.UserId = loggedUser.Id;
        billing.Notes = request.Notes ?? string.Empty;
        billing.CreatedAt = now;
        billing.UpdatedAt = now;

        await _repo.Add(billing);
        await _unitOfWork.Commit();

        return _mapper.Map<ResponseRegisteredBillingJson>(billing);
    }

    private static void Validate(RequestBillingJson request)
    {
        var validator = new BillingValidator();
        var result = validator.Validate(request);

        if (!result.IsValid)
        {
            var errorMessages = result.Errors.Select(e => e.ErrorMessage).ToList();
            throw new ErrorOnValidationException(errorMessages);
        }
    }
}
