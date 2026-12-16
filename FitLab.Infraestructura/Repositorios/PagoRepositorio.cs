using Microsoft.EntityFrameworkCore;

namespace FitLab.Infraestructura.Repositorios;

// Implementación del repositorio de pagos usando EF Core.
public class PagoRepositorio : IPagoRepositorio
{
    private readonly FitLabDbContext _context;

    public PagoRepositorio(FitLabDbContext context)
    {
        _context = context;
    }

    // Solo marca el pago como nuevo; la inserción real ocurre al llamar a Guardar
    public void Agregar(Pago pago)
    {
        _context.Pagos.Add(pago);
    }

    // Suma los montos pagados dentro de un mes y año determinados
    public async Task<decimal> IngresosDelMes(int anio, int mes)
    {
        // Límites del mes: desde el primer día hasta el primer día del mes siguiente
        var primerDia = new DateTime(anio, mes, 1);
        var primerDiaSiguiente = primerDia.AddMonths(1);

        // Se traen los montos a memoria y se suman con LINQ,
        // porque SQLite no puede sumar decimales en SQL.
        List<decimal> montos = await _context.Pagos
            .Where(p => p.Fecha >= primerDia && p.Fecha < primerDiaSiguiente)
            .Select(p => p.monto_pagado)
            .ToListAsync();

        return montos.Sum();
    }
}
