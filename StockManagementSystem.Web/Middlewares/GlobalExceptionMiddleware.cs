using Microsoft.AspNetCore.Mvc;

namespace StockManagementSystem.Web.Middlewares;

public class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro nao tratado ao processar a requisicao.");

            if (context.Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsJsonAsync(new ProblemDetails
                {
                    Title = "Falha ao processar a operacao.",
                    Detail = "Ocorreu um erro interno. Tente novamente em alguns instantes.",
                    Status = StatusCodes.Status500InternalServerError
                });
                return;
            }

            context.Response.Redirect("/Account/Error");
        }
    }
}
