using FitLab.Api.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace FitLab.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MembresiasController : ControllerBase
{
    private readonly MembresiaServicio _membresias;

    public MembresiasController(MembresiaServicio membresias)
    {
        _membresias = membresias;
    }

    // GET: api/Membresias/activas -> devuelve las membresías vigentes
    [HttpGet("activas")]
    public async Task<ActionResult<List<MembresiaResponse>>> ObtenerActivas()
    {
        var membresias = await _membresias.ObtenerActivas();

        return Ok(membresias.Select(MembresiaResponse.Desde).ToList());
    }

    // GET: api/Membresias/5 -> devuelve una membresía por su ID
    [HttpGet("{id:int}")]
    public async Task<ActionResult<MembresiaResponse>> ObtenerPorId(int id)
    {
        var membresia = await _membresias.ObtenerPorId(id);

        return Ok(MembresiaResponse.Desde(membresia));
    }
}
