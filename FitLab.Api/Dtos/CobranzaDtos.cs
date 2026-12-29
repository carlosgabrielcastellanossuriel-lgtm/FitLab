using FitLab.Core.Enums;

namespace FitLab.Api.Dtos;

// Datos de un cliente en la lista de cobranza, con su enlace de WhatsApp
public record CobranzaResponse(
    int ClienteId,
    string? Nombre,
    SemaforoPago Semaforo,
    DateTime? FechaVencimiento,
    string? Telefono,
    string? LinkWhatsApp);
