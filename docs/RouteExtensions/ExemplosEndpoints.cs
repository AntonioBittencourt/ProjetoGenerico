using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using docs.Filters;
using docs.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using docs.Dtos; // <-- Se no arquivo de DTOs estiver outro namespace (ex: docs.Models), coloque o mesmo aqui!
using System.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;




namespace docs.RouteExtensions;

public static class ExemplosEndpoints
{



    //private static readonly JsonSerializerOptions OpcoesImportacao = new(JsonSerializerDefaults.Web);

    private static readonly JsonSerializerOptions OpcoesSnakeCase = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true,
        WriteIndented = true // Deixa o JSON formatado/legível na saída
    };








    public static RouteGroupBuilder MapExemplos(this IEndpointRouteBuilder app)
    {



        //    var usuarios = new Dictionary<Guid, UsuarioDto>();
        var usuarios = new Dictionary<Guid, UsuarioInterno>();
        var grupo = app.MapGroup("/api/v1/usuarios");

        var logger = app.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("UsuariosEndpoints");


        // Função auxiliar simples para montar o envelope anaterior ao uso de filtros
        static RespostaEnvelopeDto<T> CriarEnvelope<T>(T dados, Stopwatch cronometro)
        {
            cronometro.Stop();
            return new RespostaEnvelopeDto<T>
            {
                DadosResposta = dados,
                TimestampResposta = DateTime.UtcNow.ToString("dd/MM/yyyy HH:mm:ss"),
                TempoDaResposta = $"{cronometro.ElapsedMilliseconds} ms"
            };
        }

        //grupo.MapGet("/", () => Results.Ok("lista"));
        //grupo.MapGet("/{id}", (int id) => Results.Ok($"Exemplo {id}"));


        var passwordHasher = new PasswordHasher<UsuarioInterno>();

        grupo.MapPost("/", ([FromBody] CriarUsuarioDto dto) =>
        {


            var sw = Stopwatch.StartNew();


            if (string.IsNullOrWhiteSpace(dto.Nome) ||
    string.IsNullOrWhiteSpace(dto.Email) ||
    string.IsNullOrWhiteSpace(dto.Senha))
            {
                // Log estruturado de falha sem registrar dto.Senha
                logger.LogWarning("Tentativa de cadastro inválido na rota {Rota}: campos obrigatórios ausentes.", "/api/v1/usuarios");
                return Results.BadRequest(CriarEnvelope(new { erro = "Nome, email e senha são obrigatórios." }, sw));
            }


            



            /*
            string jsonFixo = """
            [
              {   "dados_resposta": {
                       "id": "c1f21a32-98ef-4e0b-8bcb-2b2bcd3517a1",
                       "nome": "Maria Silva",
                       "email": "maria@email.com",
                       "ativo": true,
                       "criado_em": "13/10/2026 20:30:15"
                },
             "timestamp_resposta": "13/10/2026 20:30:15",
             "tempo_da_resposta": "12 ms"
            }
            ]
            """;

            try
            {
                var cadastraUsuario = JsonSerializer.Deserialize<List<EnvoltorioUsuarioDto>>(jsonFixo, OpcoesSnakeCase);
                if (cadastraUsuario is null)
                    return Results.BadRequest("JSON inválido.");

                foreach (var item in cadastraUsuario)
                {
                    //int novoId = usuarios.Count > 0 ? usuarios.Keys.Max() + 1 : 1;
                    //usuarios.Add(novoId, item);
                    var usuario = item.DadosResposta;
                    usuarios.TryAdd(usuario.Id, usuario);
                }

                return Results.Created("/api/usuarios", new { Usuarios = cadastraUsuario.Count });
            }
            catch (JsonException ex)
            {
                return Results.BadRequest($"Erro ao ler JSON: {ex.Message}");
            }*/


            var novoUsuario = new UsuarioInterno
            {
                Id = Guid.NewGuid(),
                Nome = dto.Nome.Trim(),
                Email = dto.Email.Trim(),
                //Senha = dto.Senha,
                Ativo = true,
                CriadoEm = DateTime.UtcNow
            };

            // gera o hash seguro com salt aleatório
            novoUsuario.SenhaHash = passwordHasher.HashPassword(novoUsuario, dto.Senha);

            usuarios.Add(novoUsuario.Id, novoUsuario);


            logger.LogInformation("Usuário {UsuarioId} cadastrado com sucesso em {CriadoEmUtc} (UTC).", novoUsuario.Id, novoUsuario.CriadoEm);

            var resposta = UsuarioResponseDto.FromInterno(novoUsuario);
            return Results.Created($"/api/v1/usuarios/{novoUsuario.Id}", CriarEnvelope(resposta, sw));

        })
        .WithDescription("Cadastra um usuário. Horários em UTC (dd/MM/yyyy HH:mm:ss).")
        .AddEndpointFilter<ValidacaoDtoFilter<CriarUsuarioDto>>();


        grupo.MapGet("/", () =>
        {
            //    if (!usuarios.TryGetValue(id, out var dto))
            //        return Results.NotFound();

            //     var listarUsuarios = new ListarUsuarios(
            //       id, dto.Nome, dto.Email, dto.Ativo, dto.Criado_em
            //    );

            //   return Results.Ok(usuarios.Values);

            //V2 return Results.Json(usuarios.Values, OpcoesSnakeCase);

            var sw = Stopwatch.StartNew();
            var lista = usuarios.Values.Select(UsuarioResponseDto.FromInterno);
            return Results.Ok(CriarEnvelope(lista, sw));



        })

        .WithDescription("Lista todos os usuários. Horários em UTC (dd/MM/yyyy HH:mm:ss).");



        grupo.MapGet("/{id:guid}", (Guid id) =>
        {
            //V2   if (!usuarios.TryGetValue(id, out var dto))
            // V2      return Results.NotFound();

            //V1    var ConsultarUsuariosporID = new ConsultarUsuariosporID(
            // V1      id, dto.Nome, dto.Email, dto.Ativo, dto.Criado_em
            // V1  );

            // return Results.Ok(dto);

            //  return Results.Json(dto, OpcoesSnakeCase);

            var sw = Stopwatch.StartNew();

            if (!usuarios.TryGetValue(id, out var usuario))
            {
                logger.LogWarning("Falha ao localizar usuário {UsuarioId} na operação {Metodo} {Rota}.", id, "GET", $"/api/v1/usuarios/{id}");
                return Results.NotFound(CriarEnvelope(new { erro = "Usuário não encontrado." }, sw));
            }



            return Results.Ok(CriarEnvelope(UsuarioResponseDto.FromInterno(usuario), sw));

        });




        grupo.MapPut("/{id:guid}", (Guid id, [FromBody] AtualizarUsuarioPutDto dto) =>
        {
            //v2    if (!usuarios.ContainsKey(id))
            //v2       return Results.NotFound();

            //v2    usuarios[id].Nome = dto.Nome;
            //v2    usuarios[id].Email = dto.Email;
            //v2     return Results.Created();

            var sw = Stopwatch.StartNew();

            if (!usuarios.TryGetValue(id, out var usuario))
            {
                logger.LogWarning("Falha ao localizar usuário {UsuarioId} na operação {Metodo} {Rota}.", id, "PUT", $"/api/v1/usuarios/{id}");
                return Results.NotFound(CriarEnvelope(new { erro = "Usuário não encontrado." }, sw));
            }

            

            if (string.IsNullOrWhiteSpace(dto.Nome) || string.IsNullOrWhiteSpace(dto.Email))
                return Results.BadRequest(CriarEnvelope(new { erro = "Nome e email são obrigatórios." }, sw));

            usuario.Nome = dto.Nome.Trim();
            usuario.Email = dto.Email.Trim();

            

            logger.LogInformation("Dados cadastrais do usuário {UsuarioId} atualizados.", id);
            return Results.Ok(CriarEnvelope(UsuarioResponseDto.FromInterno(usuario), sw));


        }).AddEndpointFilter<ValidacaoDtoFilter<AtualizarUsuarioPutDto>>();





        grupo.MapPatch("/{id:guid}/desativacao", (Guid id) =>
        {
            // if (!usuarios.TryGetValue(id, [FromBody] AtualizarUsuarioPatchDto dto)))
            //v2   if (!usuarios.ContainsKey(id))
            //v2       return Results.NotFound();

            //v2   usuarios[id].Ativo = false;

            // return Results.Ok(usuarios[id]);
            //v2    return Results.Json(usuarios[id], OpcoesSnakeCase);

            var sw = Stopwatch.StartNew();

            if (!usuarios.TryGetValue(id, out var usuario))
                return Results.NotFound(CriarEnvelope(new { erro = "Usuário não encontrado." }, sw));

            usuario.Ativo = false;

            return Results.Ok(CriarEnvelope(UsuarioResponseDto.FromInterno(usuario), sw));


            logger.LogInformation("Usuário {UsuarioId} desativado (Ativo = {Ativo}).", id, usuario.Ativo);

        });


        // GET /api/v1/usuarios/simular-erro - Simula uma falha inesperada no servidor
       /* grupo.MapGet("/simular-erro", () =>
        {
            throw new InvalidOperationException("Falha interna simulada para testar o middleware!");
        });*/





        return grupo;

        

        /*var exemplos = app.MapGroup("/exemplos").AddEndpointFilter<LogEndpointFilter>();
              public static RouteGroupBuilder MapExemplos(this IEndpointRouteBuilder app)
    {

        var opcoes = new JsonSerializerOptions
        {
            // camelCase: Nome -> nome
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseUpper,

            // JSON identado (só para leitura humana)
            WriteIndented = true,

            // inclui propriedades nulas na saída
            // DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        // GET /exemplos — lista todos os exemplos
        exemplos.MapGet("/", ([FromServices] ExemplosService service) =>
        {
            // esse é o handler
            Console.WriteLine("Handler");
            var json = JsonSerializer.Serialize(service.GetAll(), opcoes);
            return Results.Content(json, "application/json", statusCode: StatusCodes.Status200OK);
        }).AddEndpointFilter(async (context, next) =>
        {
            // Código antes do handler
            Console.WriteLine("Filtro inline, antes do handler");
            foreach(var arg in context.Arguments)
            {
                Console.WriteLine($"Argumento: {arg}");
            }
            var resultado = await next(context);
            // Código depois do handler
            Console.WriteLine("Filtro inline, depois do handler");
            return resultado;
        });

        // controller
        // service
        // repository

        // GET /exemplos/{id} - busca um determinado id
        exemplos.MapGet("/{id}", (int id, [FromServices] Dictionary<int, ExemploDto> bancoDados) =>
        {
            if (!bancoDados.TryGetValue(id, out var documento))
            {
                return Results.NotFound();
            }
            return Results.Ok(documento);
        }).AddEndpointFilter(async (context, next) =>
        {
            // Código antes do handler
            Console.WriteLine("Filtro inline, antes do handler");
            foreach(var arg in context.Arguments)
            {
                Console.WriteLine($"Argumento: {arg}");
            }
            var resultado = await next(context);
            // Código depois do handler
            Console.WriteLine("Filtro inline, depois do handler");
            return resultado;
        });

        // POST /exemplos - cria um novo exemplo
        exemplos.MapPost("/", (ExemploDto dto, [FromServices] Dictionary<int, ExemploDto> bancoDados) =>
        {
            var id = bancoDados.Keys.DefaultIfEmpty(0).Max() + 1;
            bancoDados.Add(id, dto);
            return Results.Created($"/exemplos/{id}", new { dto.Nome, dto.Tipo, dto.Descricao, dto.UsuariosAutorizados });
        });

        // PUT /exemplos/{id} — substitui o exemplo
        exemplos.MapPut("/{id}", (int id, ExemploDto dto, [FromServices] Dictionary<int, ExemploDto> bancoDados) =>
        {
            if (!bancoDados.ContainsKey(id))
            {
                return Results.NotFound();
            }

            bancoDados[id] = dto;
            return Results.Ok(new { Id = id, dto.Nome, dto.Tipo, dto.Descricao, dto.UsuariosAutorizados });
        });

        // PATCH /exemplos/{id} — atualiza parte do exemplo (apenas o nome)
        exemplos.MapPatch("/{id}", (int id, ExemploDto dto, [FromServices] Dictionary<int, ExemploDto> bancoDados) =>
        {
            if (!bancoDados.TryGetValue(id, out var exemplo))
            {
                return Results.NotFound();
            }

            if (string.IsNullOrWhiteSpace(dto.Nome))
            {
                return Results.BadRequest();
            }

            exemplo.Nome = dto.Nome;
            return Results.Ok(new { Id = id, exemplo.Nome, exemplo.Tipo, exemplo.Descricao, exemplo.UsuariosAutorizados });
        });

        // DELETE /exemplos/{id} — remove o exemplo
        exemplos.MapDelete("/{id}", (int id, [FromServices] Dictionary<int, ExemploDto> bancoDados) =>
        {
            // chamada para a exemplosService
            if (!bancoDados.TryGetValue(id, out var exemplo))
            {
                return Results.NotFound();
            }
            bancoDados.Remove(id);
            return Results.NoContent();
        });


        // POST /exemplos/desserializar — desserializa um JSON fixo e insere
        exemplos.MapPost("/desserializar", ([FromServices] Dictionary<int, ExemploDto> bancoDados) =>
        {
            var opcoesLeitura = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };
        
            var jsonDto = """{"nome":"texto","tipo":"docx","descricao":"word","usuariosAutorizados":["Bruno"]}""";

            try
            {
                var dto = JsonSerializer.Deserialize<ExemploDto>(jsonDto, opcoesLeitura);

                if (dto is null)
                {
                    return Results.BadRequest();
                }

                var id = bancoDados.Keys.DefaultIfEmpty(0).Max() + 1;
                bancoDados.Add(id, dto);
                return Results.Created($"/exemplos/{id}", new { dto.Nome, dto.Tipo, dto.Descricao, dto.UsuariosAutorizados });
            }
            catch (JsonException)
            {
                return Results.BadRequest();
            }
        });





        // Get /exemplos/tipo/{consulta}
        exemplos.MapGet("/tipo/{consulta:minlength(3)}", (string consulta) =>
        {
            return Results.Ok();
        });


        // Get /exemplos/consultarContrato: Lança uma exceção para teste
        exemplos.MapGet("/consultarContrato", IResult () => throw new InvalidOperationException("Falha simulada"));
        exemplos.MapGet("/consultarContratoBadRequest", IResult () => throw new BadHttpRequestException("Falha simulada do bad request"));

        return exemplos;*/

    }
}
