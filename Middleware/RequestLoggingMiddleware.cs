using System.Diagnostics;

namespace ChatBotApi.Middleware;

public class RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> log)
{
    public async Task InvokeAsync(HttpContext ctx)
    {
        var sw = Stopwatch.StartNew();
        try { await next(ctx); }
        catch (ChatBotApi.Services.IntegrationDisabledException ex) { await Write(ctx, 503, ex.Message); }
        catch (OperationCanceledException) when (ctx.RequestAborted.IsCancellationRequested) { throw; }
        catch (OperationCanceledException) { await Write(ctx, 504, "Dış servis zaman aşımına uğradı."); }
        catch (Exception ex) when (ex is HttpRequestException or Grpc.Core.RpcException or System.Text.Json.JsonException)
        {
            log.LogWarning("Dış servis hatası: {Type}", ex.GetType().Name);
            await Write(ctx, 502, "Dış servisten geçerli bir yanıt alınamadı.");
        }
        catch (UnauthorizedAccessException ex) { await Write(ctx, 401, ex.Message); }
        catch (KeyNotFoundException ex) { await Write(ctx, 404, ex.Message); }
        catch (Exception ex)
        {
            log.LogError(ex, "Beklenmeyen hata");
            await Write(ctx, 500, "Sunucu hatası.");
        }
        finally
        {
            log.LogInformation("{Method} {Path} -> {Status} ({Ms} ms)",
                ctx.Request.Method, ctx.Request.Path, ctx.Response.StatusCode, sw.ElapsedMilliseconds);
        }
    }

    private static Task Write(HttpContext ctx, int code, string msg)
    {
        if (ctx.Response.HasStarted) return Task.CompletedTask;
        ctx.Response.StatusCode = code;
        return ctx.Response.WriteAsJsonAsync(new { error = msg });
    }
}
