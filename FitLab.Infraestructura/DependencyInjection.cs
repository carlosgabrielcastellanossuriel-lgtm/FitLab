using FitLab.Infraestructura.Repositorios;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FitLab.Infraestructura;

// Aquí se registran los servicios de la capa de infraestructura.
public static class DependencyInjection
{
    // Método de extensión para que la API solo tenga que llamar a services.AddInfraestructura(...)
    public static IServiceCollection AddInfraestructura(this IServiceCollection services, string cadenaConexion)
    {
        // Registra el DbContext configurado para usar SQLite
        services.AddDbContext<FitLabDbContext>(o => o.UseSqlite(cadenaConexion));

        // La unidad de trabajo es el mismo DbContext (por eso se resuelve desde el contenedor)
        services.AddScoped<IUnidadDeTrabajo>(sp => sp.GetRequiredService<FitLabDbContext>());

        // Cada interfaz de repositorio apunta a su implementación
        services.AddScoped<IClienteRepositorio, ClienteRepositorio>();
        services.AddScoped<IMembresiaRepositorio, MembresiaRepositorio>();
        services.AddScoped<IPagoRepositorio, PagoRepositorio>();
        services.AddScoped<IAsistenciaRepositorio, AsistenciaRepositorio>();
        services.AddScoped<ISesionRepositorio, SesionRepositorio>();
        services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();

        return services;
    }
}
