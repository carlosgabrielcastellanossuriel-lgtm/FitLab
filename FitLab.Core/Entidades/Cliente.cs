using FitLab.Core.Enums; // Para usar Rol y TipoCliente
using FitLab.Core.Interfaces; // Para usar IIdentificador

namespace FitLab.Core.Entidades;

public class Cliente : IIdentificador
{
    public TipoCliente Tipo { get; }
    public string? nombre { get; private set; }
    public int edad { get; private set; }
    public Rol rol { get; private set; }
    public string? telefono { get; private set; }

    // El ID lo asigna la base de datos (EF Core)
    public int ID { get; private set; }

    // El descuento ya no se guarda: se calcula según el tipo del cliente
    public decimal descuento
    {
        get
        {
            switch (Tipo)
            {
                case TipoCliente.Regular: return 0m;
                case TipoCliente.Estudiante: return 0.15m;
                case TipoCliente.Premium: return -0.25m;
                default: return 0m;
            }
        }
    }

    public Membresia? Membresia_cliente { get; private set; } //  Aca estara el objeto completo de la membresia que haya escogido este cliente


    //**************
    // CONSTRUCTOR
    //**************
    public Cliente(TipoCliente tipo, string nombre, Rol rol, int edad, string? telefono = null)
    {
        Tipo = tipo;
        this.nombre = nombre;
        this.rol = rol;
        this.edad = edad;
        this.telefono = telefono;
    }

    // Constructor privado vacío que EF Core usa para crear la entidad desde la base de datos
    private Cliente()
    {
    }

    public void asignar_membresia(Membresia membresia)
    {
        Membresia_cliente = membresia;
    }
}
