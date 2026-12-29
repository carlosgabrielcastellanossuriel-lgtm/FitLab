using FitLab.Core.Entidades;
using FitLab.Core.Enums;

namespace FitLab.Api.Dtos;

// Datos que se reciben para registrar un cliente nuevo
public record RegistrarClienteRequest(
    string Nombre,
    int Edad,
    TipoCliente Tipo,
    Rol Rol,
    TipoMembresia TipoMembresia,
    string? Telefono = null);

// Datos de un cliente que se devuelven al cliente de la API
public record ClienteResponse(
    int Id,
    string? Nombre,
    int Edad,
    TipoCliente Tipo,
    Rol Rol,
    MembresiaResponse? Membresia,
    string? Telefono)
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
            c.Membresia_cliente is null ? null : MembresiaResponse.Desde(c.Membresia_cliente),
            c.telefono);
    }
}

// Datos resumidos de un cliente que se devuelven al buscar por nombre
public record ClienteResumenResponse(
    int Id,
    string? Nombre,
    TipoMembresia? TipoMembresia,
    SemaforoPago Semaforo,
    DateTime? FechaVencimiento)
{
    // Convierte la entidad Cliente en su DTO resumido; sin membresía el semáforo es Rojo
    public static ClienteResumenResponse Desde(Cliente c)
    {
        var membresia = c.Membresia_cliente;

        return new ClienteResumenResponse(
            c.ID,
            c.nombre,
            membresia?.Tipo,
            membresia?.Semaforo ?? SemaforoPago.Rojo,
            membresia?.fecha_vencimiento);
    }
}
