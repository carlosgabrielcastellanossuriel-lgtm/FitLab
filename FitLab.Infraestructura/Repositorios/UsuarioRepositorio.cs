using Microsoft.EntityFrameworkCore;

namespace FitLab.Infraestructura.Repositorios;

// Implementación del repositorio de usuarios usando EF Core
public class UsuarioRepositorio : IUsuarioRepositorio
{
    private readonly FitLabDbContext _context;

    public UsuarioRepositorio(FitLabDbContext context)
    {
        _context = context;
    }

    // Busca un usuario por su nombre
    public async Task<Usuario?> ObtenerPorNombre(string nombreUsuario)
    {
        return await _context.Usuarios
            .FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario);
    }

    // Indica si ya existe al menos un usuario registrado
    public async Task<bool> HayUsuarios()
    {
        return await _context.Usuarios.AnyAsync();
    }

    // Solo marca el usuario como nuevo; la inserción real ocurre al llamar a Guardar
    public void Agregar(Usuario usuario)
    {
        _context.Usuarios.Add(usuario);
    }
}
