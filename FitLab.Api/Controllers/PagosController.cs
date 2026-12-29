using FitLab.Api.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitLab.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PagosController : ControllerBase
{
    private readonly PagoServicio _pagos;

    public PagosController(PagoServicio pagos)
    {
        _pagos = pagos;
    }

    // POST: api/Pagos -> registra el pago de una membresía y devuelve 201 con su ubicación
    [HttpPost]
    public async Task<ActionResult<PagoResponse>> Registrar(RegistrarPagoRequest request)
    {
        var pago = await _pagos.Registrar(request.MembresiaId);

        var respuesta = PagoResponse.Desde(pago);

        return CreatedAtAction(nameof(Registrar), new { id = pago.ID }, respuesta);
    }

    // GET: api/Pagos/ingresos?anio=2026&mes=12 -> devuelve el total de ingresos del mes (solo dueño)
    [Authorize(Roles = "Dueno")]
    [HttpGet("ingresos")]
    public async Task<ActionResult<IngresosResponse>> IngresosDelMes([FromQuery] int anio, [FromQuery] int mes)
    {
        var total = await _pagos.IngresosDelMes(anio, mes);

        return Ok(new IngresosResponse(anio, mes, total));
    }
}
