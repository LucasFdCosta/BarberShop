using BarberShop.Communication.Requests;
using BarberShop.Communication.Responses;
using BarberShop.Domain.Repositories.Users;
using BarberShop.Domain.Security.Cryptography;
using BarberShop.Domain.Security.Tokens;
using BarberShop.Exception.BaseExceptions;

namespace BarberShop.Application.UseCases.Users.Login;

public class LoginUseCase : ILoginUseCase
{
    private readonly IUserReadOnlyRepository _userReadOnlyRepository;
    private readonly IPasswordEncrypter _passwordEncrypter;
    private readonly IAccessTokenGenerator _accessTokenGenerator;

    public LoginUseCase(IUserReadOnlyRepository userReadOnlyRepository, IPasswordEncrypter passwordEncrypter, IAccessTokenGenerator accessTokenGenerator)
    {
        _userReadOnlyRepository = userReadOnlyRepository;
        _passwordEncrypter = passwordEncrypter;
        _accessTokenGenerator = accessTokenGenerator;
    }

    public async Task<ResponseUserAuthJson> Execute(RequestLoginJson request)
    {
        var user = await _userReadOnlyRepository.GetUserByEmail(request.Email) ?? throw new InvalidLoginException();

        var validPassword = _passwordEncrypter.Verify(request.Password, user.Password);

        if (!validPassword) throw new InvalidLoginException();

        return new ResponseUserAuthJson
        {
            Name = user.Name,
            Token = _accessTokenGenerator.GenerateToken(user)
        };
    }
}
