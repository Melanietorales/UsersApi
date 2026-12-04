using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using UsersApi.Application.Exceptions;

namespace UsersApi.Api.Exceptions;
public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Ocurrió un error. TraceId: {TraceId}",
            context.TraceIdentifier);

        var (statusCode, title) = exception switch
        {
            ValidationException => (400, "Error de validacion."),
            UserNotFoundException => (404, "Usuario no encontrado."),
            AddressNotFoundException => (404, "Direccion no encontrada."),
            CurrencyAlreadyExistsException => (409, "Currency already exists."),
            CurrencyNotFoundException  => (404, "Currency no encontrado."),
            _ => (500, "Error interno del servidor.")
        };

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = statusCode == 400
                ? exception.Message
                : "Ocurrió un error inesperado.",
            Instance = context.Request.Path
        };

        problemDetails.Extensions["traceId"] = context.TraceIdentifier;

        context.Response.StatusCode = statusCode;

        await context.Response.WriteAsJsonAsync(
            problemDetails,
            cancellationToken
        );

        return true;
    }
}