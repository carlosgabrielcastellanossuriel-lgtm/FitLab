using Microsoft.EntityFrameworkCore;

namespace FitLab.Infraestructura.Repositorios;

// Implementación del repositorio de sesiones usando EF Core.
public class SesionRepositorio : ISesionRepositorio
{
    private readonly FitLabDbContext _context;

    public SesionRepositorio(FitLabDbContext context)
    {
        _context = context;
    }

    // Solo marca la sesión como nueva; la inserción real ocurre al llamar a Guardar
    public void Agregar(Sesion sesion)
    {
        _context.Sesiones.Add(sesion);
    }

    // Devuelve la primera sesión abierta (sin fecha de fin) de un cliente, o null si no tiene
    public async Task<Sesion?> ObtenerActivaDeCliente(int clienteId)
    {
        return await _context.Sesiones
            .FirstOrDefaultAsync(s => s.ClienteId == clienteId && s.Fin == null);
    }

    // Devuelve todas las sesiones que siguen abiertas, incluyendo al cliente de cada una
    public async Task<List<Sesion>> ObtenerActivas()
    {
        return await _context.Sesiones
            .Include(s => s.Cliente)
            .Where(s => s.Fin == null)
            .ToListAsync();
    }
}
