using Microsoft.Extensions.DependencyInjection;

namespace FitLab.Negocio;

// Aquí se registran los servicios de la capa de negocio.
public static class DependencyInjection
{
    // Método de extensión para que la API solo tenga que llamar a services.AddNegocio()
    public static IServiceCollection AddNegocio(this IServiceCollection services)
    {
        // Cada servicio de negocio se registra con ámbito por petición (scoped)
        services.AddScoped<ClienteServicio>();
        services.AddScoped<MembresiaServicio>();
        services.AddScoped<PagoServicio>();
        services.AddScoped<AsistenciaServicio>();
        services.AddScoped<SesionServicio>();
        services.AddScoped<PanelServicio>();
        services.AddScoped<UsuarioServicio>();

        return services;
    }
}
