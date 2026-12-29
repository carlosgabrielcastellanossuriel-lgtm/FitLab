using FitLab.Core.Entidades;

namespace FitLab.Api.Dtos;

// Datos de una sesión que se devuelven al cliente de la API
public record SesionResponse(
    int Id,
    int ClienteId,
    string? NombreCliente,
    DateTime Inicio,
    DateTime? Fin)
{
    // Convierte la entidad Sesion en su DTO de respuesta
    public static SesionResponse Desde(Sesion s)
    {
        return new SesionResponse(
            s.ID,
            s.ClienteId,
            s.Cliente?.nombre,
            s.Inicio,
            s.Fin);
    }
}
