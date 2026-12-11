using banco_api.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace banco_api.Middleware;
public class ErroMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErroMiddleware> _logger;

    public ErroMiddleware(
        RequestDelegate next,
        ILogger<ErroMiddleware> logger)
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

            var (status, titulo) = Classificar(ex);

            if (status == StatusCodes.Status500InternalServerError) 
                _logger.LogError(ex, "Ocorreu um erro durante a requisição.");
            else
                _logger.LogWarning($"Requisição rejeitada: {ex.Message}");

            await TratarAsync(context, status, titulo, ex);
        }
    }

    private static async Task TratarAsync(
        HttpContext context,
        int status,
        string titulo,
        Exception ex)
    {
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

    private static (int status, string titulo) Classificar(Exception ex) => ex switch
    {
        NaoEncontradoException => (StatusCodes.Status404NotFound, "Recurso não encontrado."),
        RegraNegocioException => (StatusCodes.Status400BadRequest, "Regra de negócio violada."),
        ConflitoException => (StatusCodes.Status409Conflict, "Conflito de estado"),
        _ => (StatusCodes.Status500InternalServerError, "Erro interno do servidor.")
    };
}