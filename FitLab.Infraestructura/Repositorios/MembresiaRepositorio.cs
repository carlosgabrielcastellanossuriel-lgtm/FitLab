using Microsoft.EntityFrameworkCore;

namespace FitLab.Infraestructura.Repositorios;

// Implementación del repositorio de membresías usando EF Core.
public class MembresiaRepositorio : IMembresiaRepositorio
{
    private readonly FitLabDbContext _context;

    public MembresiaRepositorio(FitLabDbContext context)
    {
        _context = context;
    }

    // Busca una membresía por su ID e incluye al cliente que la posee
    public async Task<Membresia?> ObtenerPorId(int id)
    {
        return await _context.Membresias
            .Include(m => m.Propietario)
            .FirstOrDefaultAsync(m => m.ID == id);
    }

    // Devuelve las membresías vigentes: activas y con fecha de vencimiento futura.
    // Se captura "ahora" en una variable porque EF no puede traducir DateTime.Now a SQL.
    public async Task<List<Membresia>> ObtenerActivas()
    {
        var ahora = DateTime.Now;

        return await _context.Membresias
            .Include(m => m.Propietario)
            .Where(m => m.Estado == Estado_membresia.Activo && m.fecha_vencimiento > ahora)
            .ToListAsync();
    }
}
