using System.IdentityModel.Tokens.Jwt;
using FitLab.Api.Auth;
using FitLab.Api.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitLab.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly UsuarioServicio _usuarios;
    private readonly TokenServicio _tokens;

    public AuthController(UsuarioServicio usuarios, TokenServicio tokens)
    {
        _usuarios = usuarios;
        _tokens = tokens;
    }

    // POST: api/auth/login -> valida las credenciales y devuelve un token JWT
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        var usuario = await _usuarios.Validar(request.Usuario, request.Clave);
        var token = _tokens.Crear(usuario);

        // La fecha de expiración se lee del mismo token para que coincida exactamente
        var expira = new JwtSecurityTokenHandler().ReadJwtToken(token).ValidTo;

        return Ok(new LoginResponse(token, usuario.NombreUsuario, usuario.Rol, expira));
    }
}
