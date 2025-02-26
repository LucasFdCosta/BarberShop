using BarberShop.Application.UseCases.ServiceRequests.Delete;
using BarberShop.Application.UseCases.ServiceRequests.GetAll;
using BarberShop.Application.UseCases.ServiceRequests.GetById;
using BarberShop.Application.UseCases.ServiceRequests.Register;
using BarberShop.Application.UseCases.ServiceRequests.Update;
using BarberShop.Communication.Requests;
using BarberShop.Communication.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberShop.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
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
    
    [HttpGet]
    [ProducesResponseType(typeof(ResponseRegisteredServiceRequestJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status204NoContent)]
    public async Task<IActionResult> GetAll([FromServices] IGetAllServiceRequestsUseCase useCase)
    {
        var result = await useCase.Execute();

        if (result.ServiceRequests.Count == 0) return NoContent();

        return Ok(result);
    }
    
    [HttpGet]
    [Route("{id}")]
    [ProducesResponseType(typeof(ResponseRegisteredServiceRequestJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAll([FromServices] IGetServiceRequestByIdUseCase useCase, [FromRoute] long id)
    {
        var result = await useCase.Execute(id);

        return Ok(result);
    }
    
    [HttpPut]
    [Route("{id}")]
    [ProducesResponseType(typeof(ResponseRegisteredServiceRequestJson), StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update([FromServices] IUpdateServiceRequestUseCase useCase, [FromRoute] long id, RequestServiceRequestJson request)
    {
        await useCase.Execute(id, request);

        return NoContent();
    }
    
    [HttpDelete]
    [Route("{id}")]
    [ProducesResponseType(typeof(ResponseRegisteredServiceRequestJson), StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromServices] IDeleteServiceRequestUseCase useCase, [FromRoute] long id)
    {
        await useCase.Execute(id);

        return NoContent();
    }
}
