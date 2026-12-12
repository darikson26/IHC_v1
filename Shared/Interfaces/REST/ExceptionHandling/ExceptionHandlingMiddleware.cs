using System.Text.Json;
using AmericanAirlines.FleetManagement.u202422620.Shared.Domain.Exceptions;
using AmericanAirlines.FleetManagement.u202422620.Shared.Interfaces.REST.Localization;
using AmericanAirlines.FleetManagement.u202422620.Shared.Interfaces.REST.Resources;

namespace AmericanAirlines.FleetManagement.u202422620.Shared.Interfaces.REST.ExceptionHandling;

public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ApiMessageLocalizer localizer,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (DomainRuleException exception)
        {
            await WriteErrorAsync(context, exception.StatusCode, localizer.Get(exception.MessageKey));
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An unhandled API error occurred.");
            await WriteErrorAsync(context, StatusCodes.Status500InternalServerError, localizer.Get("UnexpectedError"));
        }
    }

    private static async Task WriteErrorAsync(HttpContext context, int statusCode, string message)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json; charset=utf-8";
        await JsonSerializer.SerializeAsync(
            context.Response.Body,
            new ApiErrorResource(message),
            JsonOptions,
            context.RequestAborted);
    }
}
