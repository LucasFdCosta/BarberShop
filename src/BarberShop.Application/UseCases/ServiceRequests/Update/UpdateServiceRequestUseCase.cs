using AutoMapper;
using BarberShop.Communication.Requests;
using BarberShop.Domain.Repositories;
using BarberShop.Domain.Repositories.ServiceRequests;
using BarberShop.Domain.Services;
using BarberShop.Exception;
using BarberShop.Exception.BaseExceptions;

namespace BarberShop.Application.UseCases.ServiceRequests.Update;

public class UpdateServiceRequestUseCase : IUpdateServiceRequestUseCase
{
    private readonly IServiceRequestUpdateOnlyRepository _repo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILoggedUser _loggedUser;

    public UpdateServiceRequestUseCase(IServiceRequestUpdateOnlyRepository repo, IUnitOfWork unitOfWork, IMapper mapper, ILoggedUser loggedUser)
    {
        _repo = repo;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _loggedUser = loggedUser;
    }

    public async Task Execute(long id, RequestServiceRequestJson request)
    {
        Validate(id, request);

        var loggedUser = await _loggedUser.GetUser();
        
        var serviceRequest = await _repo.GetById(id);

        if (serviceRequest is null || serviceRequest.UserId != loggedUser.Id)
            throw new NotFoundException(ResourceErrorMessages.SERVICE_REQUEST_NOT_FOUND);

        _mapper.Map(request, serviceRequest);

        _repo.Update(serviceRequest);

        await _unitOfWork.Commit();
    }

    private void Validate(long id, RequestServiceRequestJson request)
    {
        var validator = new ServiceRequestValidator();

        var result = validator.Validate(request);

        if (!result.IsValid)
        {
            var errorMessages = result.Errors.Select(e => e.ErrorMessage).ToList();

            throw new ErrorOnValidationException(errorMessages);
        }
    }
}
