using AutoMapper;
using BarberShop.Communication.Requests;
using BarberShop.Domain.Repositories;
using BarberShop.Domain.Repositories.Billings;
using BarberShop.Domain.Services;
using BarberShop.Exception;
using BarberShop.Exception.BaseExceptions;

namespace BarberShop.Application.UseCases.Billings.Update;

public class UpdateBillingUseCase : IUpdateBillingUseCase
{
    private readonly IBillingUpdateOnlyRepository _repo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILoggedUser _loggedUser;

    public UpdateBillingUseCase(IBillingUpdateOnlyRepository repo, IUnitOfWork unitOfWork, IMapper mapper, ILoggedUser loggedUser)
    {
        _repo = repo;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _loggedUser = loggedUser;
    }

    public async Task Execute(Guid id, RequestBillingJson request)
    {
        Validate(request);

        var loggedUser = await _loggedUser.GetUser();
        var billing = await _repo.GetById(id);

        if (billing is null || billing.UserId != loggedUser.Id)
            throw new NotFoundException(ResourceErrorMessages.BILLING_NOT_FOUND);

        _mapper.Map(request, billing);
        billing.Notes = request.Notes ?? string.Empty;
        billing.UpdatedAt = DateTime.UtcNow;

        _repo.Update(billing);
        await _unitOfWork.Commit();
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
