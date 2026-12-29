using FitLab.Core.Entidades;

namespace FitLab.Negocio;

// Resumen general del gimnasio para mostrar en el panel del dueno
public record ResumenPanel(
    decimal IngresosMes,
    int TotalClientes,
    int Activos,
    int PorVencer,
    int Vencidos,
    int DentroAhora,
    int AsistenciasHoy);

// Servicio que arma el resumen del panel del dueno
public class PanelServicio
{
    private readonly IClienteRepositorio _clientes;
    private readonly IPagoRepositorio _pagos;
    private readonly ISesionRepositorio _sesiones;
    private readonly IAsistenciaRepositorio _asistencias;

    public PanelServicio(
        IClienteRepositorio clientes,
        IPagoRepositorio pagos,
        ISesionRepositorio sesiones,
        IAsistenciaRepositorio asistencias)
    {
        _clientes = clientes;
        _pagos = pagos;
        _sesiones = sesiones;
        _asistencias = asistencias;
    }

    // Calcula todas las cifras del resumen en una sola llamada
    public async Task<ResumenPanel> Obtener()
    {
        var ahora = DateTime.Now;

        // Se traen los clientes con su membresia para calcular el semaforo de cada uno
        var clientes = await _clientes.ObtenerTodos();

        // Semaforo de cada cliente: rojo si no tiene membresia
        var semaforos = clientes
            .Select(c => c.Membresia_cliente?.Semaforo ?? SemaforoPago.Rojo)
            .ToList();

        var activos = semaforos.Count(s => s == SemaforoPago.Verde || s == SemaforoPago.Amarillo);
        var porVencer = semaforos.Count(s => s == SemaforoPago.Amarillo);
        var vencidos = semaforos.Count(s => s == SemaforoPago.Rojo);

        // Ingresos del mes y ano actuales
        var ingresosMes = await _pagos.IngresosDelMes(ahora.Year, ahora.Month);

        // Sesiones abiertas en este momento
        var sesionesActivas = await _sesiones.ObtenerActivas();
        var dentroAhora = sesionesActivas.Count;

        // Asistencias registradas hoy
        var asistencias = await _asistencias.ObtenerTodas();
        var asistenciasHoy = asistencias.Count(a => a.fecha.Date == ahora.Date);

        return new ResumenPanel(
            ingresosMes,
            clientes.Count,
            activos,
            porVencer,
            vencidos,
            dentroAhora,
            asistenciasHoy);
    }
}
