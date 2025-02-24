using BarberShop.Domain.Repositories;
using BarberShop.Domain.Repositories.ServiceRequests;
using BarberShop.Exception;
using BarberShop.Exception.BaseExceptions;

namespace BarberShop.Application.UseCases.ServiceRequests.Delete;

public class DeleteServiceRequestUseCase : IDeleteServiceRequestUseCase
{
    private readonly IServiceRequestReadOnlyRepository _readOnlyRepo;
    private readonly IServiceRequestWriteOnlyRepository _writeOnlyRepo;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteServiceRequestUseCase(IServiceRequestReadOnlyRepository readOnlyRepo, IServiceRequestWriteOnlyRepository writeOnlyRepo, IUnitOfWork unitOfWork)
    {
        _readOnlyRepo = readOnlyRepo;
        _writeOnlyRepo = writeOnlyRepo;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(long id)
    {
        var serviceRequest = await _readOnlyRepo.GetById(id);

        if (serviceRequest is null) throw new NotFoundException(ResourceErrorMessages.SERVICE_REQUEST_NOT_FOUND);

        await _writeOnlyRepo.Delete(id);

        await _unitOfWork.Commit();
    }
}
