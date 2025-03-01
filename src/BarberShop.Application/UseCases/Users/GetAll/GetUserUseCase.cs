using AutoMapper;
using BarberShop.Communication.Responses;
using BarberShop.Domain.Services;

namespace BarberShop.Application.UseCases.Users.GetAll;

public class GetUserUseCase : IGetUserUseCase
{
    private readonly ILoggedUser _loggedUser;
    private readonly IMapper _mapper;

    public GetUserUseCase(ILoggedUser loggedUser, IMapper mapper)
    {
        _loggedUser = loggedUser;
        _mapper = mapper;
    }

    public async Task<ResponseUserJson> Execute()
    {
        var loggedUser = await _loggedUser.GetUser();

        return _mapper.Map<ResponseUserJson>(loggedUser);
    }
}
