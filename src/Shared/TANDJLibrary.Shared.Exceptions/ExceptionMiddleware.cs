using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;

namespace TANDJLibrary.Shared.Exceptions;

public class ExceptionMiddleware(RequestDelegate next, IWebHostEnvironment environment)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (status, response) = exception switch
        {
            NotFoundException e => (HttpStatusCode.NotFound, new ErrorResponse { Message = e.Message }),
            ValidationException e => (HttpStatusCode.BadRequest, new ErrorResponse { Message = e.Message, Errors = e.Errors }),
            ConflictException e => (HttpStatusCode.Conflict, new ErrorResponse { Message = e.Message }),
            UnauthorizedException e => (HttpStatusCode.Unauthorized, new ErrorResponse { Message = e.Message }),
            DomainException e => (HttpStatusCode.BadRequest, new ErrorResponse { Message = e.Message }),
            _ => (HttpStatusCode.InternalServerError, new ErrorResponse
            {
                Message = environment.IsDevelopment()
                    ? exception.Message
                    : "An unexpected error occurred."
            })
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)status;
        return context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}
