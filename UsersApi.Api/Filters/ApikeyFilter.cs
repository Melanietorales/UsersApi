
namespace UsersApi.Api.Filters;

public class ApikeyFilter : IEndpointFilter
{
    private readonly IConfiguration _configuration;

    public ApikeyFilter(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        var apiKey = _configuration["ApiKey"];

        var requestApiKey =
            context.HttpContext.Request.Headers["X-API-KEY"];

        if (string.IsNullOrEmpty(apiKey) || requestApiKey != apiKey)
        {
            return Results.Unauthorized();
        }

        return await next(context);
    }
}