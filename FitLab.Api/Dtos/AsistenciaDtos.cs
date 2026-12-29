using FitLab.Core.Entidades;

namespace FitLab.Api.Dtos;

// Datos que se reciben para registrar una asistencia
public record RegistrarAsistenciaRequest(int ClienteId);

// Datos de una asistencia que se devuelven al cliente de la API
public record AsistenciaResponse(
    int Id,
    int ClienteId,
    DateTime Fecha)
{
    // Convierte la entidad Asistencia en su DTO de respuesta
    public static AsistenciaResponse Desde(Asistencia a)
    {
        return new AsistenciaResponse(
            a.ID,
            a.IdCliente,
            a.fecha);
    }
}
