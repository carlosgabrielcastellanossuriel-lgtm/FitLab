using FitLab.Core.Entidades;
using FitLab.Core.Enums;

namespace FitLab.Api.Dtos;

// Datos que se reciben para registrar un cliente nuevo
public record RegistrarClienteRequest(
    string Nombre,
    int Edad,
    TipoCliente Tipo,
    Rol Rol,
    TipoMembresia TipoMembresia);

// Datos de un cliente que se devuelven al cliente de la API
public record ClienteResponse(
    int Id,
    string? Nombre,
    int Edad,
    TipoCliente Tipo,
    Rol Rol,
    MembresiaResponse? Membresia)
{
    // Convierte la entidad Cliente en su DTO de respuesta
    public static ClienteResponse Desde(Cliente c)
    {
        return new ClienteResponse(
            c.ID,
            c.nombre,
            c.edad,
            c.Tipo,
            c.rol,
            c.Membresia_cliente is null ? null : MembresiaResponse.Desde(c.Membresia_cliente));
    }
}
