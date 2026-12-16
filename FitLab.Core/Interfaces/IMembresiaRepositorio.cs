using FitLab.Core.Entidades; // Para usar Membresia

namespace FitLab.Core.Interfaces;

public interface IMembresiaRepositorio
{
    // Busca una membresía por su ID. Devuelve null si no existe
    Task<Membresia?> ObtenerPorId(int id);

    // Devuelve las membresías que están vigentes (activas y sin vencer)
    Task<List<Membresia>> ObtenerActivas();
}
