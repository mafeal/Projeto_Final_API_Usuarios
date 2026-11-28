namespace Projeto_Final_API_Usuarios.Filters;

public class ApiKeyEndpointFilter(IConfiguration configuration) : IEndpointFilter
{
    private const string HeaderApiKey = "x-Api-Key";

    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        var apiKey = configuration["ApiKey"];
        if (string.IsNullOrEmpty(apiKey))
        {
            return TypedResults.StatusCode(StatusCodes.Status500InternalServerError);
        }
        
        if (!context.HttpContext.Request.Headers.TryGetValue(HeaderApiKey, out var headerApiKey) 
            || string.IsNullOrEmpty(headerApiKey) 
            || headerApiKey != apiKey)
        {
            return TypedResults.Unauthorized();
        }       

        return await next(context);
    }
}