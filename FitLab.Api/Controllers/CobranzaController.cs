using FitLab.Api.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace FitLab.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CobranzaController : ControllerBase
{
    private readonly ClienteServicio _clientes;
    private readonly IConfiguration _configuration;

    public CobranzaController(ClienteServicio clientes, IConfiguration configuration)
    {
        _clientes = clientes;
        _configuration = configuration;
    }

    // GET: api/Cobranza -> devuelve los clientes por cobrar con su enlace de WhatsApp
    [HttpGet]
    public async Task<ActionResult<List<CobranzaResponse>>> Obtener()
    {
        var clientes = await _clientes.ObtenerPorCobrar();
        var gimnasio = _configuration["Gimnasio:Nombre"];

        var respuesta = clientes.Select(c =>
        {
            var membresia = c.Membresia_cliente;
            var semaforo = membresia?.Semaforo ?? SemaforoPago.Rojo;
            var fecha = membresia?.fecha_vencimiento;

            string? linkWhatsApp = null;

            if (!string.IsNullOrWhiteSpace(c.telefono))
            {
                // El mensaje depende del semáforo: Rojo (vencida) o Amarillo (por vencer)
                var mensaje = semaforo == SemaforoPago.Amarillo
                    ? $"Hola {c.nombre}, tu membresía de {gimnasio} vence el {fecha:dd/MM/yyyy}. ¿Te la renovamos?"
                    : $"Hola {c.nombre}, tu membresía de {gimnasio} venció el {fecha:dd/MM/yyyy}. Cuando quieras renovarla, aquí te esperamos.";

                linkWhatsApp = $"https://wa.me/{c.telefono}?text={Uri.EscapeDataString(mensaje)}";
            }

            return new CobranzaResponse(
                c.ID,
                c.nombre,
                semaforo,
                fecha,
                c.telefono,
                linkWhatsApp);
        }).ToList();

        return Ok(respuesta);
    }
}
