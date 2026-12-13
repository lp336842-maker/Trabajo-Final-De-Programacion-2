namespace LigaBaloncesto.Api.Middleware;

public class ManejadorErrores
{
    private readonly RequestDelegate _next;

    public ManejadorErrores(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (KeyNotFoundException ex)
        {
            await Responder(context, 404, ex.Message);
        }
        catch (ArgumentException ex)
        {
            await Responder(context, 400, ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            await Responder(context, 409, ex.Message);
        }
    }

    private static async Task Responder(HttpContext context, int codigo, string mensaje)
    {
        context.Response.StatusCode = codigo;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { error = mensaje });
    }
}