using Microsoft.AspNetCore.Diagnostics;

namespace docs.RouteExtensions;

public static class ErrorEndpoints
{
    public static RouteHandlerBuilder MapErrorEndpoint(this IEndpointRouteBuilder app)
    {
        return app.Map("/Error", (HttpContext context, ILogger<Program> logger) =>
        {
            var feature = context.Features.Get<IExceptionHandlerPathFeature>();
            if(feature?.Error is BadHttpRequestException requisicaoInvalida)
            {
                // poderia adicionar log aqui
                return Results.Problem(
                    title: "Requisição inválida",
                    statusCode: requisicaoInvalida.StatusCode
                );
            }

            logger.LogError(feature?.Error, "Erro não tratado em {caminho}. ", feature?.Path);
            return Results.Problem(
                    title: "Erro inesperado",
                    statusCode: StatusCodes.Status500InternalServerError
                );
        });
    }
}
