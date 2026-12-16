using FitLab.Core.Entidades; // Para usar Sesion

namespace FitLab.Core.Interfaces;

public interface ISesionRepositorio
{
    // Marca una sesión nueva para insertarla (se guarda al llamar a Guardar)
    void Agregar(Sesion sesion);

    // Devuelve la sesión abierta (sin fecha de fin) de un cliente, o null si no tiene
    Task<Sesion?> ObtenerActivaDeCliente(int clienteId);

    // Devuelve todas las sesiones que siguen abiertas
    Task<List<Sesion>> ObtenerActivas();
}
