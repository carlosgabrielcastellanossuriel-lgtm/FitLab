using FitLab.Core.Entidades;

namespace FitLab.Api.Dtos;

// Datos que se reciben para registrar un pago
public record RegistrarPagoRequest(int MembresiaId);

// Datos de un pago que se devuelven al cliente de la API
public record PagoResponse(
    int Id,
    int MembresiaId,
    decimal Monto,
    DateTime Fecha,
    MembresiaResponse Membresia)
{
    // Convierte la entidad Pago en su DTO de respuesta
    public static PagoResponse Desde(Pago p)
    {
        return new PagoResponse(
            p.ID,
            p.MembresiaId,
            p.monto_pagado,
            p.Fecha,
            MembresiaResponse.Desde(p.membresia));
    }
}

// Datos del total de ingresos de un mes
public record IngresosResponse(int Anio, int Mes, decimal Total);
