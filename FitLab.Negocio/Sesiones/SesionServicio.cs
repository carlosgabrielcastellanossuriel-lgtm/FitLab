using FitLab.Core.Entidades;
using Microsoft.Extensions.Logging;

namespace FitLab.Negocio;

// Servicio con las reglas de negocio relacionadas con las sesiones
public class SesionServicio
{
    private readonly ISesionRepositorio _sesiones;
    private readonly IUnidadDeTrabajo _unidad;
    private readonly ILogger<SesionServicio> _logger;

    public SesionServicio(
        ISesionRepositorio sesiones,
        IUnidadDeTrabajo unidad,
        ILogger<SesionServicio> logger)
    {
        _sesiones = sesiones;
        _unidad = unidad;
        _logger = logger;
    }

    // Cierra la sesión abierta de un cliente
    public async Task<Sesion> Cerrar(int clienteId)
    {
        var sesion = await _sesiones.ObtenerActivaDeCliente(clienteId);

        // Si el cliente no tiene sesión abierta no hay nada que cerrar
        if (sesion is null)
        {
            throw new Regla_negocio_exception("El cliente no tiene una sesión abierta");
        }

        // Se marca el fin de la sesión y se guarda el cambio
        sesion.Cerrar();
        await _unidad.Guardar();

        _logger.LogInformation(
            "Sesión {Id} cerrada para el cliente {ClienteId}",
            sesion.ID,
            clienteId);

        return sesion;
    }

    // Devuelve todas las sesiones que siguen abiertas
    public async Task<List<Sesion>> ObtenerActivas()
    {
        return await _sesiones.ObtenerActivas();
    }
}
