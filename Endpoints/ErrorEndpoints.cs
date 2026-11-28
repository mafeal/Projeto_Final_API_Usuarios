using Microsoft.AspNetCore.Diagnostics;

namespace Projeto_Final_API_Usuarios.Endpoints;

public static class ErrorEndpoints
{
    public static RouteHandlerBuilder MapErrorEndpoint(this IEndpointRouteBuilder app)
    {
        return app.Map("/Error", (HttpContext context, ILogger<Program> logger) =>
        {
            var feature = context.Features.Get<IExceptionHandlerPathFeature>();
            if(feature?.Error is BadHttpRequestException requisicaoInvalida)
            {
                logger.LogError("[ERRO][EXCEPTION_HANDLER] - Requisição inválida não tratada.");
                return Results.Problem(
                    title: "Requisição inválida",
                    statusCode: requisicaoInvalida.StatusCode
                );
            }

            logger.LogError(feature?.Error, "[ERRO][EXCEPTION_HANDLER] - Erro não tratado em {caminho}. ", feature?.Path);
            return Results.Problem(
                    title: "Erro inesperado",
                    statusCode: StatusCodes.Status500InternalServerError
                );
        });
    }
}
