// Program.cs
using docs.Middlewares;
using docs.Repositories;
using docs.RouteExtensions;
using docs.Services;
using System.Text.Json.Serialization;

using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);



builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
    options.SerializerOptions.PropertyNameCaseInsensitive = true;
    options.SerializerOptions.WriteIndented = true;
});


builder.Services.Configure<RouteHandlerOptions>(options =>
{
    options.ThrowOnBadRequest = true;
});

// banco de dados simulado, em memória: id -> exemplo
var bancoDados = new Dictionary<int, ExemploDto>();
bancoDados.Add(1, new ExemploDto("Injetado", "PDF"));

builder.Services.AddSingleton(bancoDados);
builder.Services.AddScoped<ExemplosService>(); // injeta exemplos service
builder.Services.AddScoped<ExemplosRepository>(); // injeta exemplos repository

// // Configuração global
// builder.Services.Configure<JsonOptions>(options =>
// {
//     options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
//     options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenReading;
// });


// // Versão mais moderna
// builder.Services.AddProblemDetails();
var app = builder.Build();


app.Logger.LogInformation(
    "API de Usuários iniciada no ambiente {Ambiente} em {TimestampUtc} (UTC)",
    app.Environment.EnvironmentName,
    DateTime.UtcNow.ToString("dd/MM/yyyy HH:mm:ss"));



// Versão mais antiga, mas 100% funcional ainda
app.UseExceptionHandler("/Error");

// // Versão mais moderna
// app.UseExceptionHandler();

// // Usar esse aqui SOMENTE em ambiente de desenvolvimento, pois expõe o código fonte!
// app.UseDeveloperExceptionPage();


// Inclusão de middlewares

// // Middleware inline (telemetria)
// app.Use(async (context, next) =>
// {
//     // Antes do next, executa na ida
//     Console.WriteLine($"-> Método {context.Request.Method}, Caminho {context.Request.Path}");

//     var cronometro = Stopwatch.StartNew();

//     await next(context); // Separa o comportamento "request" (ida) do "response" (volta) do middleware

//     // Depois do next, executa na volta

//     cronometro.Stop();

//     Console.WriteLine($"<- Status: {context.Response.StatusCode}, Duração: {cronometro.ElapsedMilliseconds}ms");
// });

// Classe de middleware, acrescentado o tratamento de exceções

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<LogTimestampMiddleware>();

app.Use(async (context, next) =>
{
    Console.WriteLine("Ida: A");
    await next(context);
    Console.WriteLine("Volta: A");
});

app.Use(async (context, next) =>
{
    Console.WriteLine("Ida: B");
    await next(context);
    Console.WriteLine("Volta: B");
});

// Short Circuit (curto circuito)
app.Use(async (context, next) =>
{
    if(context.Request.Path.StartsWithSegments("/admin"))
    {
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        return;
    }
    await next(context);
});


app.MapShortCircuit(404, "favicon.ico", "robots.txt");

app.MapExemplos();

// Versão mais antiga, mas 100% funcional ainda
app.MapErrorEndpoint();

app.Run();


// Mover para pasta "Dtos" na raiz do programa
public class ExemploDto(string Nome, string Tipo)
{
    public string Nome { get; set; } = Nome;
    public string Tipo { get; set; } = Tipo;
    public string? Descricao { get; set; }
    public List<string>? UsuariosAutorizados { get; set; }
}

public class ExemploDtoResponse(string Nome, string Tipo)
{
    // [JsonPropertyName("nome_documento")] // vale para serialização e desserialização
    public string Nome { get; set; } = Nome;
    public string Tipo { get; set; } = Tipo;
    public string? Descricao { get; set; }
    [JsonIgnore] // vale para serialização e desserialização
    public List<string>? UsuariosAutorizados { get; set; }
}