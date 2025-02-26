using AutoMapper;
using BarberShop.Communication.Requests;
using BarberShop.Communication.Responses;
using BarberShop.Domain.Entities;
using BarberShop.Domain.Repositories;
using BarberShop.Domain.Repositories.ServiceRequests;
using BarberShop.Exception.BaseExceptions;

namespace BarberShop.Application.UseCases.ServiceRequests.Register;

public class RegisterServiceRequestUseCase : IRegisterServiceRequestUseCase
{
    private readonly IServiceRequestWriteOnlyRepository _repo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public RegisterServiceRequestUseCase(IServiceRequestWriteOnlyRepository repo, IUnitOfWork unitOfWork, IMapper mapper)
    {
        _repo = repo;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ResponseRegisteredServiceRequestJson> Execute(RequestServiceRequestJson request)
    {
        Validate(request);

        var serviceRequest = _mapper.Map<ServiceRequest>(request);
        serviceRequest.UserId = 1;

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
