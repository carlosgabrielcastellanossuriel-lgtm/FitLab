using FitLab.Core.Entidades;
using Microsoft.Extensions.Logging;

namespace FitLab.Negocio;

// Servicio con las reglas de negocio relacionadas con las asistencias
public class AsistenciaServicio
{
    private readonly IClienteRepositorio _clientes;
    private readonly IAsistenciaRepositorio _asistencias;
    private readonly ISesionRepositorio _sesiones;
    private readonly IUnidadDeTrabajo _unidad;
    private readonly ILogger<AsistenciaServicio> _logger;

    public AsistenciaServicio(
        IClienteRepositorio clientes,
        IAsistenciaRepositorio asistencias,
        ISesionRepositorio sesiones,
        IUnidadDeTrabajo unidad,
        ILogger<AsistenciaServicio> logger)
    {
        _clientes = clientes;
        _asistencias = asistencias;
        _sesiones = sesiones;
        _unidad = unidad;
        _logger = logger;
    }

    // Registra la asistencia de un cliente y abre una sesión nueva
    public async Task<Asistencia> Registrar(int clienteId)
    {
        var cliente = await _clientes.ObtenerPorId(clienteId);

        // Si el cliente no existe se lanza una excepción
        if (cliente is null)
        {
            throw new ID_no_encontrado_exception($"No existe un cliente con ID {clienteId}");
        }

        // El cliente debe tener una membresía vigente para asistir
        if (cliente.Membresia_cliente is null || !cliente.Membresia_cliente.EstaVigente)
        {
            throw new Regla_negocio_exception("La membresía no está vigente");
        }

        // Un cliente no puede tener dos sesiones abiertas a la vez
        var sesionActiva = await _sesiones.ObtenerActivaDeCliente(clienteId);
        if (sesionActiva is not null)
        {
            throw new Regla_negocio_exception("El cliente ya tiene una sesión abierta");
        }

        // Se crea la asistencia y la sesión que se abre con ella
        var asistencia = new Asistencia(clienteId);
        var sesion = new Sesion(cliente);

        // Se agregan y se guardan en la base de datos
        _asistencias.Agregar(asistencia);
        _sesiones.Agregar(sesion);
        await _unidad.Guardar();

        _logger.LogInformation(
            "Asistencia registrada con ID {Id} para el cliente {ClienteId}",
            asistencia.ID,
            clienteId);

        return asistencia;
    }

    // Devuelve todas las asistencias registradas
    public async Task<List<Asistencia>> ObtenerTodas()
    {
        return await _asistencias.ObtenerTodas();
    }

    // Devuelve las asistencias de un cliente, validando que el cliente exista
    public async Task<List<Asistencia>> ObtenerPorCliente(int clienteId)
    {
        var cliente = await _clientes.ObtenerPorId(clienteId);

        if (cliente is null)
        {
            throw new ID_no_encontrado_exception($"No existe un cliente con ID {clienteId}");
        }

        return await _asistencias.ObtenerPorCliente(clienteId);
    }
}
