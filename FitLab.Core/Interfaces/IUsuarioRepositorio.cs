using FitLab.Core.Entidades; // Para usar Usuario

namespace FitLab.Core.Interfaces;

public interface IUsuarioRepositorio
{
    // Busca un usuario por su nombre. Devuelve null si no existe
    Task<Usuario?> ObtenerPorNombre(string nombreUsuario);

    // Indica si ya existe al menos un usuario en la base de datos
    Task<bool> HayUsuarios();

    // Marca un usuario nuevo para insertarlo (se guarda al llamar a Guardar)
    void Agregar(Usuario usuario);
}
