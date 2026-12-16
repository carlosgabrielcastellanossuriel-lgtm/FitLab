using FitLab.Core.Entidades; // Para usar Asistencia

namespace FitLab.Core.Interfaces;

public interface IAsistenciaRepositorio
{
    // Marca una asistencia nueva para insertarla (se guarda al llamar a Guardar)
    void Agregar(Asistencia asistencia);

    // Devuelve todas las asistencias registradas
    Task<List<Asistencia>> ObtenerTodas();

    // Devuelve las asistencias de un cliente en particular
    Task<List<Asistencia>> ObtenerPorCliente(int clienteId);
}
