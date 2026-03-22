using BarberShop.Domain.Repositories;
using BarberShop.Domain.Repositories.Billings;
using BarberShop.Domain.Services;
using BarberShop.Exception;
using BarberShop.Exception.BaseExceptions;

namespace BarberShop.Application.UseCases.Billings.Delete;

public class DeleteBillingUseCase : IDeleteBillingUseCase
{
    private readonly IBillingReadOnlyRepository _readOnlyRepo;
    private readonly IBillingWriteOnlyRepository _writeOnlyRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILoggedUser _loggedUser;

    public DeleteBillingUseCase(IBillingReadOnlyRepository readOnlyRepo, IBillingWriteOnlyRepository writeOnlyRepo, IUnitOfWork unitOfWork, ILoggedUser loggedUser)
    {
        _readOnlyRepo = readOnlyRepo;
        _writeOnlyRepo = writeOnlyRepo;
        _unitOfWork = unitOfWork;
        _loggedUser = loggedUser;
    }

    public async Task Execute(Guid id)
    {
        var loggedUser = await _loggedUser.GetUser();
        var billing = await _readOnlyRepo.GetById(id);

        if (billing is null || billing.UserId != loggedUser.Id)
            throw new NotFoundException(ResourceErrorMessages.BILLING_NOT_FOUND);

        await _writeOnlyRepo.Delete(id);
        await _unitOfWork.Commit();
    }
}
