using FitLab.Api.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace FitLab.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly ClienteServicio _clientes;

    public ClientesController(ClienteServicio clientes)
    {
        _clientes = clientes;
    }

    // POST: api/Clientes -> registra un cliente y devuelve 201 con su ubicación
    [HttpPost]
    public async Task<ActionResult<ClienteResponse>> Registrar(RegistrarClienteRequest request)
    {
        var cliente = await _clientes.Registrar(
            request.Nombre,
            request.Edad,
            request.Tipo,
            request.Rol,
            request.TipoMembresia,
            request.Telefono);

        var respuesta = ClienteResponse.Desde(cliente);

        return CreatedAtAction(nameof(ObtenerPorId), new { id = cliente.ID }, respuesta);
    }

    // GET: api/Clientes -> devuelve todos los clientes
    [HttpGet]
    public async Task<ActionResult<List<ClienteResponse>>> ObtenerTodos()
    {
        var clientes = await _clientes.ObtenerTodos();

        return Ok(clientes.Select(ClienteResponse.Desde).ToList());
    }

    // GET: api/Clientes/buscar?texto=... -> busca clientes por nombre
    [HttpGet("buscar")]
    public async Task<ActionResult<List<ClienteResumenResponse>>> Buscar([FromQuery] string? texto)
    {
        var clientes = await _clientes.Buscar(texto);

        return Ok(clientes.Select(ClienteResumenResponse.Desde).ToList());
    }

    // GET: api/Clientes/5 -> devuelve un cliente por su ID
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClienteResponse>> ObtenerPorId(int id)
    {
        var cliente = await _clientes.ObtenerPorId(id);

        return Ok(ClienteResponse.Desde(cliente));
    }
}
