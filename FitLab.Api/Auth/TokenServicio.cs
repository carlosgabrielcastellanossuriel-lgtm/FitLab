using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace FitLab.Api.Auth;

// Crea los tokens JWT firmados que usa la API para autenticar a los usuarios
public class TokenServicio
{
    private readonly IConfiguration _configuracion;

    public TokenServicio(IConfiguration configuracion)
    {
        _configuracion = configuracion;
    }

    // Genera un JWT con el ID, nombre y rol del usuario, firmado con HMAC SHA256
    public string Crear(Usuario usuario)
    {
        // La clave secreta se lee de configuración (user-secrets o variables de entorno)
        var clave = _configuracion["Jwt:Clave"];
        if (string.IsNullOrWhiteSpace(clave))
        {
            throw new InvalidOperationException("Falta Jwt:Clave (usa dotnet user-secrets)");
        }

        var emisor = _configuracion["Jwt:Emisor"] ?? "FitLab";
        var audiencia = _configuracion["Jwt:Audiencia"] ?? "FitLab";
        var minutos = int.TryParse(_configuracion["Jwt:Minutos"], out var valor) ? valor : 480;

        // Claims que identifican al usuario dentro del token
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.ID.ToString()),
            new Claim(ClaimTypes.Name, usuario.NombreUsuario),
            new Claim(ClaimTypes.Role, usuario.Rol.ToString())
        };

        var claveFirma = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(clave));
        var credenciales = new SigningCredentials(claveFirma, SecurityAlgorithms.HmacSha256);

        var ahora = DateTime.UtcNow;
        var token = new JwtSecurityToken(
            issuer: emisor,
            audience: audiencia,
            claims: claims,
            notBefore: ahora,
            expires: ahora.AddMinutes(minutos),
            signingCredentials: credenciales);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
