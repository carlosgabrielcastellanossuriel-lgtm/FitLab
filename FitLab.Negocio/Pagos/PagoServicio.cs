using FitLab.Core.Entidades;
using Microsoft.Extensions.Logging;

namespace FitLab.Negocio;

// Servicio con las reglas de negocio relacionadas con los pagos
public class PagoServicio
{
    private readonly IMembresiaRepositorio _membresias;
    private readonly IPagoRepositorio _pagos;
    private readonly IUnidadDeTrabajo _unidad;
    private readonly ILogger<PagoServicio> _logger;

    public PagoServicio(
        IMembresiaRepositorio membresias,
        IPagoRepositorio pagos,
        IUnidadDeTrabajo unidad,
        ILogger<PagoServicio> logger)
    {
        _membresias = membresias;
        _pagos = pagos;
        _unidad = unidad;
        _logger = logger;
    }

    // Registra el pago de una membresía: la activa/extiende y guarda el pago
    public async Task<Pago> Registrar(int membresiaId)
    {
        var membresia = await _membresias.ObtenerPorId(membresiaId);

        // Si la membresía no existe se lanza una excepción
        if (membresia is null)
        {
            throw new ID_no_encontrado_exception($"No existe una membresía con ID {membresiaId}");
        }

        // No se puede pagar una membresía cancelada
        if (membresia.Estado == Estado_membresia.Cancelada)
        {
            throw new Regla_negocio_exception("La membresía está cancelada");
        }

        // Se actualiza la membresía y se crea el pago asociado
        membresia.RegistrarPago();
        var pago = new Pago(membresia);

        // Se agrega y se guarda en la base de datos
        _pagos.Agregar(pago);
        await _unidad.Guardar();

        _logger.LogInformation(
            "Pago registrado con ID {Id} para la membresía {MembresiaId} por {Monto}",
            pago.ID,
            membresia.ID,
            pago.monto_pagado);

        return pago;
    }

    // Devuelve el total de ingresos de un mes y año determinados
    public async Task<decimal> IngresosDelMes(int anio, int mes)
    {
        // El mes debe estar entre 1 y 12 y el año debe ser razonable
        if (mes < 1 || mes > 12 || anio < 2000)
        {
            throw new Regla_negocio_exception("Mes o año no válido");
        }

        return await _pagos.IngresosDelMes(anio, mes);
    }
}
