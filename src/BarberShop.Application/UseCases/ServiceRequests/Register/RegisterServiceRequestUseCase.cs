using AutoMapper;
using BarberShop.Communication.Requests;
using BarberShop.Communication.Responses;
using BarberShop.Domain.Entities;
using BarberShop.Domain.Repositories;
using BarberShop.Domain.Repositories.ServiceRequests;
using BarberShop.Domain.Services;
using BarberShop.Exception.BaseExceptions;

namespace BarberShop.Application.UseCases.ServiceRequests.Register;

public class RegisterServiceRequestUseCase : IRegisterServiceRequestUseCase
{
    private readonly IServiceRequestWriteOnlyRepository _repo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILoggedUser _loggedUser;

    public RegisterServiceRequestUseCase(IServiceRequestWriteOnlyRepository repo, IUnitOfWork unitOfWork, IMapper mapper, ILoggedUser loggedUser)
    {
        _repo = repo;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _loggedUser = loggedUser;
    }

    public async Task<ResponseRegisteredServiceRequestJson> Execute(RequestServiceRequestJson request)
    {
        Validate(request);

        var loggedUser = await _loggedUser.GetUser();

        var serviceRequest = _mapper.Map<ServiceRequest>(request);
        serviceRequest.UserId = loggedUser.Id;

        await _repo.Add(serviceRequest);

        await _unitOfWork.Commit();

        return _mapper.Map<ResponseRegisteredServiceRequestJson>(serviceRequest);
    }

    private void Validate(RequestServiceRequestJson request)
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
