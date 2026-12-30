using FluentValidation;

namespace EmployeeApi.Api.Middleware;

public sealed class ValidationExceptionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ValidationException exception) when (!context.Response.HasStarted)
        {
            var errors = exception.Errors.GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(
                new HttpValidationProblemDetails(errors) { Status = 400 },
                options: (System.Text.Json.JsonSerializerOptions?)null, contentType: "application/problem+json",
                cancellationToken: context.RequestAborted);
        }
    }
}
