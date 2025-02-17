using BarberShop.Communication.Responses;
using BarberShop.Exception;
using BarberShop.Exception.BaseExceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BarberShop.API.Filters;

public class ExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is BarberShopException)
        {
            HandleProjectException(context);
        }
        else
        {
            HandleUnknownException(context);
        }
    }

    private void HandleProjectException(ExceptionContext context)
    {
        var barberShopException = (BarberShopException)context.Exception;

        var errorsResponse = new ResponseErrorJson(barberShopException.GetErrors());

        context.HttpContext.Response.StatusCode = barberShopException.StatusCode;
        context.Result = new ObjectResult(errorsResponse);
    }

    private void HandleUnknownException(ExceptionContext context)
    {
        var errorResponse = new ResponseErrorJson(ResourceErrorMessages.UNKNOWN_ERROR);

        context.HttpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Result = new ObjectResult(errorResponse);
    }
}
