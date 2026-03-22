using AutoMapper;
using BarberShop.Communication.Responses;
using BarberShop.Domain.Repositories.Billings;
using BarberShop.Domain.Services;
using BarberShop.Exception;
using BarberShop.Exception.BaseExceptions;

namespace BarberShop.Application.UseCases.Billings.GetById;

public class GetBillingByIdUseCase : IGetBillingByIdUseCase
{
    private readonly IBillingReadOnlyRepository _repo;
    private readonly IMapper _mapper;
    private readonly ILoggedUser _loggedUser;

    public GetBillingByIdUseCase(IBillingReadOnlyRepository repo, IMapper mapper, ILoggedUser loggedUser)
    {
        _repo = repo;
        _mapper = mapper;
        _loggedUser = loggedUser;
    }

    public async Task<ResponseBillingJson> Execute(Guid id)
    {
        var loggedUser = await _loggedUser.GetUser();
        var billing = await _repo.GetById(id);

        if (billing is null || billing.UserId != loggedUser.Id)
            throw new NotFoundException(ResourceErrorMessages.BILLING_NOT_FOUND);

        return _mapper.Map<ResponseBillingJson>(billing);
    }
}
