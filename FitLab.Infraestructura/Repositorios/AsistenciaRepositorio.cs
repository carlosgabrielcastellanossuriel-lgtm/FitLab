using Microsoft.EntityFrameworkCore;

namespace FitLab.Infraestructura.Repositorios;

// Implementación del repositorio de asistencias usando EF Core.
public class AsistenciaRepositorio : IAsistenciaRepositorio
{
    private readonly FitLabDbContext _context;

    public AsistenciaRepositorio(FitLabDbContext context)
    {
        _context = context;
    }

    // Solo marca la asistencia como nueva; la inserción real ocurre al llamar a Guardar
    public void Agregar(Asistencia asistencia)
    {
        _context.Asistencias.Add(asistencia);
    }

    // Devuelve todas las asistencias, de la más reciente a la más antigua
    public async Task<List<Asistencia>> ObtenerTodas()
    {
        return await _context.Asistencias
            .OrderByDescending(a => a.fecha)
            .ToListAsync();
    }

    // Devuelve las asistencias de un cliente en particular, de la más reciente a la más antigua
    public async Task<List<Asistencia>> ObtenerPorCliente(int clienteId)
    {
        return await _context.Asistencias
            .Where(a => a.IdCliente == clienteId)
            .OrderByDescending(a => a.fecha)
            .ToListAsync();
    }
}
