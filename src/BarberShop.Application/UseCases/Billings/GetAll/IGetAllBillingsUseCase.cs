using BarberShop.Communication.Requests;
using BarberShop.Communication.Responses;

namespace BarberShop.Application.UseCases.Billings.GetAll;

public interface IGetAllBillingsUseCase
{
    Task<ResponseBillingsJson> Execute(RequestFilterBillingsJson request);
}
