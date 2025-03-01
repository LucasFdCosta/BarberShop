using AutoMapper;
using BarberShop.Communication.Requests;
using BarberShop.Domain.Repositories;
using BarberShop.Domain.Repositories.Users;
using BarberShop.Domain.Services;
using BarberShop.Exception;
using BarberShop.Exception.BaseExceptions;
using FluentValidation.Results;

namespace BarberShop.Application.UseCases.Users.Update;

public class UpdateUserUseCase : IUpdateUserUseCase
{
    private readonly ILoggedUser _loggedUser;
    private readonly IUserReadOnlyRepository _readOnlyRepo;
    private readonly IUserUpdateOnlyRepository _updateOnlyRepo;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateUserUseCase(ILoggedUser loggedUser, IUserReadOnlyRepository readOnlyRepo, IUserUpdateOnlyRepository updateOnlyRepo, IUnitOfWork unitOfWork)
    {
        _loggedUser = loggedUser;
        _readOnlyRepo = readOnlyRepo;
        _updateOnlyRepo = updateOnlyRepo;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(RequestUpdateUserJson request)
    {
        var loggedUser = await _loggedUser.GetUser();

        await Validate(request, loggedUser.Email);

        var user = await _updateOnlyRepo.GetById(loggedUser.Id);

        user.Name = request.Name;
        user.Email = request.Email;

        _updateOnlyRepo.Update(user);

        await _unitOfWork.Commit();
    }

    private async Task Validate(RequestUpdateUserJson request, string currentEmail)
    {
        var validator = new UpdateUserValidator();

        var validationResult = validator.Validate(request);

        if (!currentEmail.Equals(request.Email))
        {
            var isAlreadyInUse = await _readOnlyRepo.IsEmailAlreadyInUse(request.Email);

            if (isAlreadyInUse)
                validationResult.Errors.Add(new ValidationFailure(nameof(request.Email), ResourceErrorMessages.EMAIL_ALREADY_REGISTERED));
        }

        if (!validationResult.IsValid)
        {
            var errorMessages = validationResult.Errors.Select(e => e.ErrorMessage).ToList();

            throw new ErrorOnValidationException(errorMessages);
        }
    }
}
