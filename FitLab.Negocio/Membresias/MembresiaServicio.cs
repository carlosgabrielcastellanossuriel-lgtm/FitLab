using FitLab.Core.Entidades;

namespace FitLab.Negocio;

// Servicio con las reglas de negocio relacionadas con las membresías
public class MembresiaServicio
{
    private readonly IMembresiaRepositorio _membresias;

    public MembresiaServicio(IMembresiaRepositorio membresias)
    {
        _membresias = membresias;
    }

    // Devuelve una membresía por su ID o lanza una excepción si no existe
    public async Task<Membresia> ObtenerPorId(int id)
    {
        var membresia = await _membresias.ObtenerPorId(id);

        if (membresia is null)
        {
            throw new ID_no_encontrado_exception($"No existe una membresía con ID {id}");
        }

        return membresia;
    }

    // Devuelve la lista de membresías vigentes (activas y sin vencer)
    public async Task<List<Membresia>> ObtenerActivas()
    {
        return await _membresias.ObtenerActivas();
    }
}
