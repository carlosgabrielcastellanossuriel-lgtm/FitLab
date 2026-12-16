using Microsoft.Extensions.DependencyInjection;

namespace FitLab.Negocio;

// Aquí se registran los servicios de la capa de negocio.
public static class DependencyInjection
{
    // Método de extensión para que la API solo tenga que llamar a services.AddNegocio()
    public static IServiceCollection AddNegocio(this IServiceCollection services)
    {
        // Por ahora no hay servicios que registrar; se devuelve la colección tal cual
        return services;
    }
}
