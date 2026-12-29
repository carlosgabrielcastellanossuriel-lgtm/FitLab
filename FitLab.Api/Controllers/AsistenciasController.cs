using FitLab.Api.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace FitLab.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AsistenciasController : ControllerBase
{
    private readonly AsistenciaServicio _asistencias;

    public AsistenciasController(AsistenciaServicio asistencias)
    {
        _asistencias = asistencias;
    }

    // POST: api/Asistencias -> registra una asistencia y devuelve 201 con su ubicación
    [HttpPost]
    public async Task<ActionResult<AsistenciaResponse>> Registrar(RegistrarAsistenciaRequest request)
    {
        var asistencia = await _asistencias.Registrar(request.ClienteId);

        var respuesta = AsistenciaResponse.Desde(asistencia);

        return CreatedAtAction(nameof(Registrar), new { id = asistencia.ID }, respuesta);
    }

    // GET: api/Asistencias?clienteId=5 -> devuelve todas las asistencias o solo las de un cliente
    [HttpGet]
    public async Task<ActionResult<List<AsistenciaResponse>>> Obtener([FromQuery] int? clienteId)
    {
        var asistencias = clienteId is null
            ? await _asistencias.ObtenerTodas()
            : await _asistencias.ObtenerPorCliente(clienteId.Value);

        return Ok(asistencias.Select(AsistenciaResponse.Desde).ToList());
    }
}
