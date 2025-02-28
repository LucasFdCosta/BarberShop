using AutoMapper;
using BarberShop.Communication.Responses;
using BarberShop.Domain.Repositories.ServiceRequests;
using BarberShop.Domain.Services;

namespace BarberShop.Application.UseCases.ServiceRequests.GetAll;

public class GetAllServiceRequestsUseCase : IGetAllServiceRequestsUseCase
{
    private readonly IServiceRequestReadOnlyRepository _repo;
    private readonly IMapper _mapper;
    private readonly ILoggedUser _loggedUser;

    public GetAllServiceRequestsUseCase(IServiceRequestReadOnlyRepository repo, IMapper mapper, ILoggedUser loggedUser)
    {
        _repo = repo;
        _mapper = mapper;
        _loggedUser = loggedUser;
    }

    public async Task<ResponseServiceRequestsJson> Execute()
    {
        var loggedUser = await _loggedUser.GetUser();

        var serviceRequests = await _repo.GetAll();

        var loggedUserServiceRequests = serviceRequests.Where(sr => sr.UserId == loggedUser.Id);

        return new ResponseServiceRequestsJson
        {
            ServiceRequests = _mapper.Map<List<ResponseShortServiceRequestJson>>(loggedUserServiceRequests)
        };
    }
}
