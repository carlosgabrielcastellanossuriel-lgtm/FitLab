using FitLab.Core.Interfaces; // Para usar IIdentificador

namespace FitLab.Core.Entidades;

public class Pago : IIdentificador
{
    public Membresia membresia { get; private set;}
    // El ID lo asigna la base de datos (EF Core)
    public int ID { get; private set; }
    public int MembresiaId { get; private set; } // Clave foránea hacia Membresia
    public DateTime Fecha { get; private set;}
    public decimal monto_pagado { get; private set;}
    
    //**************
    // CONSTRUCTOR
    //**************
    public Pago(Membresia membresia)
    {
        this.membresia = membresia;

        Fecha = DateTime.Now;

        monto_pagado = membresia.tarifa;
    }

    // Constructor privado vacío que EF Core usa para crear la entidad desde la base de datos
    private Pago()
    {
        membresia = null!;
    }
}
