using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitLab.Api.Controllers;

[ApiController]
[Authorize(Roles = "Dueno")]
[Route("api/panel")]
public class PanelController : ControllerBase
{
    private readonly PanelServicio _panel;

    public PanelController(PanelServicio panel)
    {
        _panel = panel;
    }

    // GET: api/panel/resumen -> devuelve el resumen general para el dueno
    [HttpGet("resumen")]
    public async Task<ActionResult<ResumenPanel>> Obtener()
    {
        var resumen = await _panel.Obtener();

        return Ok(resumen);
    }
}
