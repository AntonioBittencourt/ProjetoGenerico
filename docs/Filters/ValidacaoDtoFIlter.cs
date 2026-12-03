using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using docs.Dtos;

namespace docs.Filters;

public class ValidacaoDtoFilter<T> : IEndpointFilter where T : class
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var sw = Stopwatch.StartNew();

        // Procura nos argumentos da rota o DTO do tipo T (CriarUsuarioDto, AtualizarUsuarioPutDto, etc.)
        var dto = context.Arguments.OfType<T>().FirstOrDefault();

        if (dto is null)
        {
            sw.Stop();
            return Results.BadRequest(new RespostaEnvelopeDto<object>
            {
                DadosResposta = new { erro = "O corpo da requisição é obrigatório." },
                TimestampResposta = DateTime.UtcNow.ToString("dd/MM/yyyy HH:mm:ss"),
                TempoDaResposta = $"{sw.ElapsedMilliseconds} ms"
            });
        }

        // Executa todas as validações ([Required], [EmailAddress], etc.) declaradas no DTO
        var resultadosValidacao = new List<ValidationResult>();
        var contextoValidacao = new ValidationContext(dto);

        if (!Validator.TryValidateObject(dto, contextoValidacao, resultadosValidacao, validateAllProperties: true))
        {
            sw.Stop();
            var erros = resultadosValidacao.Select(r => r.ErrorMessage ?? "Campo inválido.");

            return Results.BadRequest(new RespostaEnvelopeDto<object>
            {
                DadosResposta = new { erros },
                TimestampResposta = DateTime.UtcNow.ToString("dd/MM/yyyy HH:mm:ss"),
                TempoDaResposta = $"{sw.ElapsedMilliseconds} ms"
            });
        }

        // Se estiver tudo válido, segue normalmente para o seu endpoint
        return await next(context);
    }
}
