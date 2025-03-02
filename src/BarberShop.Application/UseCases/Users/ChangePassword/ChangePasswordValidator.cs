using BarberShop.Communication.Requests;
using FluentValidation;

namespace BarberShop.Application.UseCases.Users.ChangePassword;

public class ChangePasswordValidator : AbstractValidator<RequestChangePasswordJson>
{
    public ChangePasswordValidator()
    {
        RuleFor(p => p.NewPassword).SetValidator(new PasswordValidator<RequestChangePasswordJson>());
    }
}
