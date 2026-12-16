using FitLab.Core.Entidades; // Para usar Cliente

namespace FitLab.Core.Interfaces;

public interface IClienteRepositorio
{
    // Busca un cliente por su ID. Devuelve null si no existe
    Task<Cliente?> ObtenerPorId(int id);

    // Devuelve todos los clientes
    Task<List<Cliente>> ObtenerTodos();

    // Marca un cliente nuevo para insertarlo (se guarda al llamar a Guardar)
    void Agregar(Cliente cliente);
}
