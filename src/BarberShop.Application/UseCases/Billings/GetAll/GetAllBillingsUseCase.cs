using AutoMapper;
using BarberShop.Communication.Responses;
using BarberShop.Domain.Repositories.Billings;
using BarberShop.Domain.Services;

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

    public async Task<ResponseBillingsJson> Execute()
    {
        var loggedUser = await _loggedUser.GetUser();
        var billings = await _repo.GetAll();

        return new ResponseBillingsJson
        {
            Billings = _mapper.Map<List<ResponseShortBillingJson>>(billings.Where(b => b.UserId == loggedUser.Id))
        };
    }
}
