using FitLab.Core.Enums; // Para usar TipoMembresia
using FitLab.Core.Interfaces; // Para usar IIdentificador

namespace FitLab.Core.Entidades;
// [ai-assisted]
public enum Estado_membresia{
    Inactivo,
    Activo,
    Vencida,
    Cancelada
};

public class Membresia : IIdentificador
{
    public TipoMembresia Tipo { get; }

    // La tarifa depende del tipo de membresía y del descuento del propietario
    public decimal tarifa
    {
        get
        {
            decimal tarifa_base;

            switch (Tipo)
            {
                case TipoMembresia.Mensual: tarifa_base = 1500m; break;
                case TipoMembresia.Trimestral: tarifa_base = 4000m; break;
                case TipoMembresia.Anual: tarifa_base = 14000m; break;
                default: tarifa_base = 0m; break;
            }

            return tarifa_base - (tarifa_base * descuento);
        }
    }

    public DateTime fecha_vencimiento { get; private set; }

    // El ID lo asigna la base de datos (EF Core)
    public int ID { get; private set; }
    public int ClienteId { get; private set; } // Clave foránea hacia Cliente
    public DateTime fecha_inicio { get; private set;}
    public DateTime fecha_creacion { get; private set; }
    public Estado_membresia Estado { get; private set; }
    public decimal descuento { get; private set;}
    public Cliente Propietario { get; private set; }

    // Una membresía está vigente solo si está activa y todavía no vence
    public bool EstaVigente => Estado == Estado_membresia.Activo && fecha_vencimiento > DateTime.Now;

    // Semáforo de pago calculado: rojo si no está vigente, amarillo si vence en 3 días o menos, verde si no
    public SemaforoPago Semaforo
    {
        get
        {
            if (!EstaVigente)
            {
                return SemaforoPago.Rojo;
            }

            if (fecha_vencimiento <= DateTime.Now.AddDays(3))
            {
                return SemaforoPago.Amarillo;
            }

            return SemaforoPago.Verde;
        }
    }

    //**************
    // CONSTRUCTOR
    //**************
    public Membresia(TipoMembresia tipo, Cliente cliente)
    {
        Tipo = tipo;

        fecha_creacion = DateTime.Now;

        fecha_inicio = DateTime.Now;

        Estado = Estado_membresia.Inactivo;

        Propietario = cliente;

        descuento = cliente.descuento;

        // La primera fecha de vencimiento depende del tipo de membresía
        fecha_vencimiento = Calcular_fecha_vencimiento(fecha_inicio);
    }

    // Constructor privado vacío que EF Core usa para crear la entidad desde la base de datos
    private Membresia()
    {
        Propietario = null!;
    }

    // Registra un pago: activa la membresía y extiende su período.
    // Si todavía estaba vigente, el nuevo período arranca al vencer el actual;
    // si ya venció (o estaba inactiva), arranca hoy.
    public void RegistrarPago()
    {
        DateTime desde = EstaVigente ? fecha_vencimiento : DateTime.Now;

        fecha_inicio = desde;
        fecha_vencimiento = Calcular_fecha_vencimiento(desde);
        Estado = Estado_membresia.Activo;
    }

    // Calcula la fecha de vencimiento según el tipo, partiendo de una fecha dada
    private DateTime Calcular_fecha_vencimiento(DateTime desde)
    {
        switch (Tipo)
        {
            case TipoMembresia.Mensual: return desde.AddMonths(1);
            case TipoMembresia.Trimestral: return desde.AddMonths(3);
            case TipoMembresia.Anual: return desde.AddYears(1);
            default: return desde;
        }
    }
}
