using FitLab.Core.Entidades; // Para usar Pago

namespace FitLab.Core.Interfaces;

public interface IPagoRepositorio
{
    // Marca un pago nuevo para insertarlo (se guarda al llamar a Guardar)
    void Agregar(Pago pago);

    // Suma el monto de todos los pagos de un mes y año determinados
    Task<decimal> IngresosDelMes(int anio, int mes);
}
