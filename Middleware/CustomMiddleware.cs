using Microsoft.AspNetCore.Mvc;

public class CustomMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<CustomMiddleware> _logger;

    public CustomMiddleware(
        RequestDelegate next,
        ILogger<CustomMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            if (context.Response.HasStarted)
                throw;

            _logger.LogError(ex, "Ocorreu um erro durante a requisição.");

            await TratarAsync(context, ex);
        }
    }

    private static async Task TratarAsync(
        HttpContext context,
        Exception ex)
    {
        var (status, titulo) = Classificar(ex);

        var problema = new ProblemDetails
        {
            Status = status,
            Title = titulo,
            Detail = status == StatusCodes.Status500InternalServerError
                ? "Ocorreu um erro inesperado no servidor."
                : ex.Message
        };

        context.Response.StatusCode = status;

        await context.Response.WriteAsJsonAsync(problema);
    }

    private static (int status, string titulo) Classificar(Exception ex)
    {
        if (ex is SaldoInsuficienteException)
            return (StatusCodes.Status400BadRequest, "Saldo insuficiente.");
            
        return (
            StatusCodes.Status500InternalServerError,
            "Erro interno do servidor."
        );
    }
}