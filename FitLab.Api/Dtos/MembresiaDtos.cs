using FitLab.Core.Entidades;
using FitLab.Core.Enums;

namespace FitLab.Api.Dtos;

// Datos de una membresía que se devuelven al cliente de la API
public record MembresiaResponse(
    int Id,
    TipoMembresia Tipo,
    Estado_membresia Estado,
    decimal Tarifa,
    DateTime FechaInicio,
    DateTime FechaVencimiento,
    bool Vigente,
    SemaforoPago Semaforo)
{
    // Convierte la entidad Membresia en su DTO de respuesta
    public static MembresiaResponse Desde(Membresia m)
    {
        return new MembresiaResponse(
            m.ID,
            m.Tipo,
            m.Estado,
            m.tarifa,
            m.fecha_inicio,
            m.fecha_vencimiento,
            m.EstaVigente,
            m.Semaforo);
    }
}
