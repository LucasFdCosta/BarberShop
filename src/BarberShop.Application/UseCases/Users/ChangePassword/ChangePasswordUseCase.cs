using BarberShop.Communication.Requests;
using BarberShop.Domain.Entities;
using BarberShop.Domain.Repositories;
using BarberShop.Domain.Repositories.Users;
using BarberShop.Domain.Security.Cryptography;
using BarberShop.Domain.Services;
using BarberShop.Exception;
using BarberShop.Exception.BaseExceptions;
using FluentValidation.Results;

namespace BarberShop.Application.UseCases.Users.ChangePassword;

public class ChangePasswordUseCase : IChangePasswordUseCase
{
    private readonly IUserUpdateOnlyRepository _userUpdateOnlyRepository;
    private readonly ILoggedUser _loggedUser;
    private readonly IPasswordEncrypter _passwordEncrypter;
    private readonly IUnitOfWork _unitOfWork;

    public ChangePasswordUseCase(IUserUpdateOnlyRepository userUpdateOnlyRepository, ILoggedUser loggedUser, IPasswordEncrypter passwordEncrypter, IUnitOfWork unitOfWork)
    {
        _userUpdateOnlyRepository = userUpdateOnlyRepository;
        _loggedUser = loggedUser;
        _passwordEncrypter = passwordEncrypter;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(RequestChangePasswordJson request)
    {
        var loggedUser = await _loggedUser.GetUser();

        Validate(request, loggedUser);

        var user = await _userUpdateOnlyRepository.GetById(loggedUser.Id);

        user.Password = _passwordEncrypter.Encrypt(request.NewPassword);

        _userUpdateOnlyRepository.Update(user);

        await _unitOfWork.Commit();
    }

    private void Validate(RequestChangePasswordJson request, User loggedUser)
    {
        var validate = new ChangePasswordValidator();

        var result = validate.Validate(request);

        var passworMatches = _passwordEncrypter.Verify(request.Password, loggedUser.Password);

        if (!passworMatches) result.Errors.Add(new ValidationFailure(string.Empty, ResourceErrorMessages.WRONG_PASSWORD));

        if (!result.IsValid)
        {
            var errorMessages = result.Errors.Select(e => e.ErrorMessage).ToList();

            throw new ErrorOnValidationException(errorMessages);
        }
    }
}
