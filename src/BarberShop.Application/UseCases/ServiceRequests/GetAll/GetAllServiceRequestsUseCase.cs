using AutoMapper;
using BarberShop.Communication.Responses;
using BarberShop.Domain.Repositories.ServiceRequests;

namespace BarberShop.Application.UseCases.ServiceRequests.GetAll;

public class GetAllServiceRequestsUseCase : IGetAllServiceRequestsUseCase
{
    private readonly IServiceRequestReadOnlyRepository _repo;
    private readonly IMapper _mapper;

    public GetAllServiceRequestsUseCase(IServiceRequestReadOnlyRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<ResponseServiceRequestsJson> Execute()
    {
        var serviceRequests = await _repo.GetAll();

        return new ResponseServiceRequestsJson
        {
            ServiceRequests = _mapper.Map<List<ResponseShortServiceRequestJson>>(serviceRequests)
        };
    }
}
