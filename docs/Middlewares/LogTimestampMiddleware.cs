using System.Diagnostics;

namespace docs.Middlewares;

public class LogTimestampMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var cronometro = Stopwatch.StartNew();
        var inicio = DateTime.UtcNow;
        
        Console.WriteLine($"-> {context.Request.Method} {context.Request.Path} às {inicio:HH:mm:ss.fff} (UTC)");

        await next(context);

        cronometro.Stop();
        Console.WriteLine($"<- {context.Response.StatusCode} em {cronometro.ElapsedMilliseconds}ms");
    }
}

// public static class LogTimestampExtensions
// {
//     public static IApplicationBuilder UseLogTimestamp(this IApplicationBuilder app) => {
//         app.UseMiddleware<LogTimestampMiddleware>();
//     }
// }

// Extensions
// | -> middlewareExtension