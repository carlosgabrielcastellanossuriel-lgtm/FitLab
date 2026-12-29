using Microsoft.EntityFrameworkCore;

namespace FitLab.Infraestructura.Repositorios;

// Implementación del repositorio de clientes usando EF Core.
// El DbContext se recibe por constructor (lo inyecta el contenedor de dependencias).
public class ClienteRepositorio : IClienteRepositorio
{
    private readonly FitLabDbContext _context;

    public ClienteRepositorio(FitLabDbContext context)
    {
        _context = context;
    }

    // Busca un cliente por su ID e incluye su membresía asociada
    public async Task<Cliente?> ObtenerPorId(int id)
    {
        return await _context.Clientes
            .Include(c => c.Membresia_cliente)
            .FirstOrDefaultAsync(c => c.ID == id);
    }

    // Devuelve todos los clientes, cada uno con su membresía asociada
    public async Task<List<Cliente>> ObtenerTodos()
    {
        return await _context.Clientes
            .Include(c => c.Membresia_cliente)
            .ToListAsync();
    }

    // Busca clientes cuyo nombre contiene el texto, con su membresía asociada,
    // ordenados por nombre y con un máximo de 20 resultados
    public async Task<List<Cliente>> Buscar(string texto)
    {
        return await _context.Clientes
            .Include(c => c.Membresia_cliente)
            .Where(c => EF.Functions.Like(c.nombre, $"%{texto}%"))
            .OrderBy(c => c.nombre)
            .Take(20)
            .ToListAsync();
    }

    // Solo marca el cliente como nuevo; la inserción real ocurre al llamar a Guardar
    public void Agregar(Cliente cliente)
    {
        _context.Clientes.Add(cliente);
    }
}
