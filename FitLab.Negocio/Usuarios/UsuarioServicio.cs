using Microsoft.AspNetCore.Identity;

namespace FitLab.Negocio;

// Servicio con las reglas de negocio relacionadas con los usuarios del sistema
public class UsuarioServicio
{
    private readonly IUsuarioRepositorio _usuarios;
    private readonly IUnidadDeTrabajo _unidad;

    public UsuarioServicio(IUsuarioRepositorio usuarios, IUnidadDeTrabajo unidad)
    {
        _usuarios = usuarios;
        _unidad = unidad;
    }

    // Crea un usuario nuevo con la clave cifrada
    public async Task<Usuario> Crear(string nombreUsuario, string clave, RolUsuario rol)
    {
        // El nombre de usuario no puede estar vacío
        var nombre = nombreUsuario?.Trim();
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new Regla_negocio_exception("El nombre de usuario es obligatorio");
        }

        // La clave debe tener al menos 8 caracteres
        if (string.IsNullOrEmpty(clave) || clave.Length < 8)
        {
            throw new Regla_negocio_exception("La clave debe tener al menos 8 caracteres");
        }

        // El nombre de usuario no puede repetirse
        var existente = await _usuarios.ObtenerPorNombre(nombre);
        if (existente is not null)
        {
            throw new Regla_negocio_exception("El nombre de usuario ya existe");
        }

        // Se cifra la clave antes de guardarla
        var hash = new PasswordHasher<Usuario>().HashPassword(null!, clave);
        var usuario = new Usuario(nombre, hash, rol);

        _usuarios.Agregar(usuario);
        await _unidad.Guardar();

        return usuario;
    }

    // Valida las credenciales de un usuario; lanza No_autorizado_exception si no coinciden
    public async Task<Usuario> Validar(string nombreUsuario, string clave)
    {
        var usuario = await _usuarios.ObtenerPorNombre(nombreUsuario);
        if (usuario is null)
        {
            throw new No_autorizado_exception("Usuario o clave incorrectos");
        }

        var resultado = new PasswordHasher<Usuario>()
            .VerifyHashedPassword(null!, usuario.ClaveHash, clave);

        if (resultado == PasswordVerificationResult.Failed)
        {
            throw new No_autorizado_exception("Usuario o clave incorrectos");
        }

        return usuario;
    }

    // Crea el usuario dueño inicial solo si todavía no hay ningún usuario
    public async Task CrearDuenoSiNoExiste(string nombreUsuario, string clave)
    {
        if (await _usuarios.HayUsuarios())
        {
            return;
        }

        await Crear(nombreUsuario, clave, RolUsuario.Dueno);
    }
}
