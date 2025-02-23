using AutoMapper;
using BarberShop.Communication.Responses;
using BarberShop.Domain.Repositories.ServiceRequests;
using BarberShop.Exception;
using BarberShop.Exception.BaseExceptions;

namespace BarberShop.Application.UseCases.ServiceRequests.GetById;

public class GetServiceRequestByIdUseCase : IGetServiceRequestByIdUseCase
{
    private readonly IServiceRequestReadOnlyRepository _repo;
    private readonly IMapper _mapper;

    public GetServiceRequestByIdUseCase(IServiceRequestReadOnlyRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<ResponseServiceRequestJson> Execute(long id)
    {
        var serviceRequest = await _repo.GetById(id);

        if (serviceRequest is null) throw new NotFoundException(ResourceErrorMessages.SERVICE_REQUEST_NOT_FOUND);

        return _mapper.Map<ResponseServiceRequestJson>(serviceRequest);
    }
}
