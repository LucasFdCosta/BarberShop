using AutoMapper;
using BarberShop.Communication.Responses;
using BarberShop.Domain.Repositories.ServiceRequests;
using BarberShop.Domain.Services;
using BarberShop.Exception;
using BarberShop.Exception.BaseExceptions;

namespace BarberShop.Application.UseCases.ServiceRequests.GetById;

public class GetServiceRequestByIdUseCase : IGetServiceRequestByIdUseCase
{
    private readonly IServiceRequestReadOnlyRepository _repo;
    private readonly IMapper _mapper;
    private readonly ILoggedUser _loggedUser;

    public GetServiceRequestByIdUseCase(IServiceRequestReadOnlyRepository repo, IMapper mapper, ILoggedUser loggedUser)
    {
        _repo = repo;
        _mapper = mapper;
        _loggedUser = loggedUser;
    }

    public async Task<ResponseServiceRequestJson> Execute(long id)
    {
        var loggedUser = await _loggedUser.GetUser();

        var serviceRequest = await _repo.GetById(id);

        if (serviceRequest is null || serviceRequest.UserId != loggedUser.Id)
            throw new NotFoundException(ResourceErrorMessages.SERVICE_REQUEST_NOT_FOUND);

        return _mapper.Map<ResponseServiceRequestJson>(serviceRequest);
    }
}
