using FitLab.Api.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace FitLab.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SesionesController : ControllerBase
{
    private readonly SesionServicio _sesiones;

    public SesionesController(SesionServicio sesiones)
    {
        _sesiones = sesiones;
    }

    // GET: api/Sesiones/activas -> devuelve las sesiones que siguen abiertas
    [HttpGet("activas")]
    public async Task<ActionResult<List<SesionResponse>>> ObtenerActivas()
    {
        var sesiones = await _sesiones.ObtenerActivas();

        return Ok(sesiones.Select(SesionResponse.Desde).ToList());
    }

    // POST: api/Sesiones/5/cerrar -> cierra la sesión abierta del cliente
    [HttpPost("{clienteId:int}/cerrar")]
    public async Task<ActionResult<SesionResponse>> Cerrar(int clienteId)
    {
        var sesion = await _sesiones.Cerrar(clienteId);

        return Ok(SesionResponse.Desde(sesion));
    }
}
