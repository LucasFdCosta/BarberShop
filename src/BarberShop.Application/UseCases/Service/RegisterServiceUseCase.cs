using BarberShop.Communication.Requests;
using BarberShop.Communication.Responses;

namespace BarberShop.Application.UseCases.Service;

public class RegisterServiceUseCase : IRegisterServiceUseCase
{
    public ResponseRegisteredServiceJson Execute(RequestServiceJson request)
    {
        return new ResponseRegisteredServiceJson
        {
            Title = request.Title
        };
    }
}
