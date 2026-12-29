using Microsoft.Extensions.Logging;

namespace FitLab.Negocio;

// Servicio con las reglas de negocio relacionadas con los clientes
public class ClienteServicio
{
    private readonly IClienteRepositorio _clientes;
    private readonly IUnidadDeTrabajo _unidad;
    private readonly ILogger<ClienteServicio> _logger;

    public ClienteServicio(
        IClienteRepositorio clientes,
        IUnidadDeTrabajo unidad,
        ILogger<ClienteServicio> logger)
    {
        _clientes = clientes;
        _unidad = unidad;
        _logger = logger;
    }

    // Registra un cliente nuevo junto con su membresía inicial
    public async Task<Cliente> Registrar(
        string nombre,
        int edad,
        TipoCliente tipo,
        Rol rol,
        TipoMembresia tipoMembresia)
    {
        // El nombre no puede estar vacío
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new Regla_negocio_exception("El nombre es obligatorio");
        }

        // La edad debe estar dentro de un rango válido
        if (edad < 1 || edad > 120)
        {
            throw new Regla_negocio_exception("La edad no es válida");
        }

        // Se crea el cliente con el nombre sin espacios sobrantes
        var cliente = new Cliente(tipo, nombre.Trim(), rol, edad);

        // Se crea la membresía inicial y se asocia al cliente
        var membresia = new Membresia(tipoMembresia, cliente);
        cliente.asignar_membresia(membresia);

        // Se agrega y se guarda en la base de datos
        _clientes.Agregar(cliente);
        await _unidad.Guardar();

        _logger.LogInformation(
            "Cliente registrado con ID {Id} y membresía {TipoMembresia}",
            cliente.ID,
            tipoMembresia);

        return cliente;
    }

    // Devuelve un cliente por su ID o lanza una excepción si no existe
    public async Task<Cliente> ObtenerPorId(int id)
    {
        var cliente = await _clientes.ObtenerPorId(id);

        if (cliente is null)
        {
            throw new ID_no_encontrado_exception($"No existe un cliente con ID {id}");
        }

        return cliente;
    }

    // Devuelve la lista de todos los clientes
    public async Task<List<Cliente>> ObtenerTodos()
    {
        return await _clientes.ObtenerTodos();
    }

    // Busca clientes por nombre; si el texto es nulo o tiene menos de 2 caracteres
    // (tras quitar espacios), devuelve una lista vacía sin consultar la base de datos
    public async Task<List<Cliente>> Buscar(string? texto)
    {
        var filtro = texto?.Trim();

        if (string.IsNullOrEmpty(filtro) || filtro.Length < 2)
        {
            return new List<Cliente>();
        }

        return await _clientes.Buscar(filtro);
    }
}
