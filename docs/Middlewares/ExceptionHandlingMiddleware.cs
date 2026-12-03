using System.Diagnostics;
using System.Text.Json;
using docs.Dtos;

namespace docs.Middlewares;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    private static readonly JsonSerializerOptions OpcoesSnakeCase = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        WriteIndented = true
    };

    public async Task InvokeAsync(HttpContext context)
    {
        var cronometro = Stopwatch.StartNew();

        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            cronometro.Stop();
            //logger.LogError(ex, "Erro inesperado na requisição {Method} {Path}", context.Request.Method, context.Request.Path);
            logger.LogWarning("Erro capturado em {Method} {Path}: {Mensagem}", context.Request.Method, context.Request.Path, ex.Message);

            // Define status 400 se o cliente enviou JSON inválido/malformado, ou 500 para outros erros
            var statusCode = ex is BadHttpRequestException or JsonException
                ? StatusCodes.Status400BadRequest
                : StatusCodes.Status500InternalServerError;

            var mensagem = statusCode == StatusCodes.Status400BadRequest
                ? "Requisição inválida ou JSON malformado."
                : "Ocorreu um erro interno inesperado no servidor.";

            var envelope = new RespostaEnvelopeDto<object>
            {
                DadosResposta = new { erro = mensagem },
                TimestampResposta = DateTime.UtcNow.ToString("dd/MM/yyyy HH:mm:ss"),
                TempoDaResposta = $"{cronometro.ElapsedMilliseconds} ms"
            };

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json; charset=utf-8";

            await context.Response.WriteAsync(JsonSerializer.Serialize(envelope, OpcoesSnakeCase));
        }
    }
}
