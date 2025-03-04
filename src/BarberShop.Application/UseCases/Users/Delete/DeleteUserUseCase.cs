
using AutoMapper;
using BarberShop.Domain.Repositories;
using BarberShop.Domain.Repositories.Users;
using BarberShop.Domain.Services;

namespace BarberShop.Application.UseCases.Users.Delete;

public class DeleteUserUseCase : IDeleteUserUseCase
{
    private readonly ILoggedUser _loggedUser;
    private readonly IUserWriteOnlyRepository _repo;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteUserUseCase(ILoggedUser loggedUser, IUserWriteOnlyRepository repo, IUnitOfWork unitOfWork)
    {
        _loggedUser = loggedUser;
        _repo = repo;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute()
    {
        var user = await _loggedUser.GetUser();

        await _repo.Delete(user);

        await _unitOfWork.Commit();
    }
}
