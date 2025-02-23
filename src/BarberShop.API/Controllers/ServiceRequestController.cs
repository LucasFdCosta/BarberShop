using BarberShop.Application.UseCases.ServiceRequests.Register;
using BarberShop.Communication.Requests;
using BarberShop.Communication.Responses;
using Microsoft.AspNetCore.Mvc;

namespace BarberShop.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ServiceRequestController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ResponseRegisteredServiceRequestJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Register([FromServices] IRegisterServiceRequestUseCase useCase, RequestServiceRequestJson request)
    {
        var result = await useCase.Execute(request);

        return Created(string.Empty, result);
    }
}
