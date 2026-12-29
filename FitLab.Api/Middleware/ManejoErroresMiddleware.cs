namespace FitLab.Api.Middleware;

// Middleware que atrapa las excepciones lanzadas por la API y las convierte en respuestas JSON
// con el formato { "error": "<mensaje>" }, evitando repetir try/catch en los controladores.
public class ManejoErroresMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ManejoErroresMiddleware> _logger;

    public ManejoErroresMiddleware(RequestDelegate next, ILogger<ManejoErroresMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // Deja pasar la petición al resto del pipeline (controladores, etc.)
            await _next(context);
        }
        catch (ID_no_encontrado_exception ex)
        {
            // Recurso no encontrado -> 404 Not Found
            await EscribirErrorAsync(context, StatusCodes.Status404NotFound, ex.Message);
        }
        catch (Regla_negocio_exception ex)
        {
            // Regla de negocio incumplida -> 400 Bad Request
            await EscribirErrorAsync(context, StatusCodes.Status400BadRequest, ex.Message);
        }
        catch (No_autorizado_exception ex)
        {
            // Credenciales inválidas o acceso no permitido -> 401 Unauthorized
            await EscribirErrorAsync(context, StatusCodes.Status401Unauthorized, ex.Message);
        }
        catch (Exception ex)
        {
            // Cualquier otro error se registra para depuración y se devuelve un mensaje genérico -> 500
            _logger.LogError(ex, "Error no controlado en la API");
            await EscribirErrorAsync(context, StatusCodes.Status500InternalServerError, "Error interno del servidor");
        }
    }

    // Escribe el código de estado y el cuerpo JSON { "error": "<mensaje>" }
    private static async Task EscribirErrorAsync(HttpContext context, int statusCode, string mensaje)
    {
        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(new { error = mensaje });
    }
}
