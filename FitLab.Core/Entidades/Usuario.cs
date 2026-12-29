using FitLab.Core.Enums; // Para usar RolUsuario
using FitLab.Core.Interfaces; // Para usar IIdentificador

namespace FitLab.Core.Entidades;

// Usuario del sistema (dueño o recepción). Todavía sin login ni JWT.
public class Usuario : IIdentificador
{
    // El ID lo asigna la base de datos (EF Core)
    public int ID { get; private set; }
    public string NombreUsuario { get; private set; } = string.Empty;
    public string ClaveHash { get; private set; } = string.Empty;
    public RolUsuario Rol { get; private set; }

    //**************
    // CONSTRUCTOR
    //**************
    public Usuario(string nombreUsuario, string claveHash, RolUsuario rol)
    {
        NombreUsuario = nombreUsuario;
        ClaveHash = claveHash;
        Rol = rol;
    }

    // Constructor privado vacío que EF Core usa para crear la entidad desde la base de datos
    private Usuario()
    {
    }
}
