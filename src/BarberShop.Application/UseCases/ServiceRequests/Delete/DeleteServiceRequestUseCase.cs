using BarberShop.Domain.Repositories;
using BarberShop.Domain.Repositories.ServiceRequests;
using BarberShop.Domain.Services;
using BarberShop.Exception;
using BarberShop.Exception.BaseExceptions;

namespace BarberShop.Application.UseCases.ServiceRequests.Delete;

public class DeleteServiceRequestUseCase : IDeleteServiceRequestUseCase
{
    private readonly IServiceRequestReadOnlyRepository _readOnlyRepo;
    private readonly IServiceRequestWriteOnlyRepository _writeOnlyRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILoggedUser _loggedUser;

    public DeleteServiceRequestUseCase(IServiceRequestReadOnlyRepository readOnlyRepo, IServiceRequestWriteOnlyRepository writeOnlyRepo, IUnitOfWork unitOfWork, ILoggedUser loggedUser)
    {
        _readOnlyRepo = readOnlyRepo;
        _writeOnlyRepo = writeOnlyRepo;
        _unitOfWork = unitOfWork;
        _loggedUser = loggedUser;
    }

    public async Task Execute(long id)
    {
        var loggedUser = await _loggedUser.GetUser();

        var serviceRequest = await _readOnlyRepo.GetById(id);

        if (serviceRequest is null || serviceRequest.UserId != loggedUser.Id)
            throw new NotFoundException(ResourceErrorMessages.SERVICE_REQUEST_NOT_FOUND);

        await _writeOnlyRepo.Delete(id);

        await _unitOfWork.Commit();
    }
}
