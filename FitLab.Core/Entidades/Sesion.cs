namespace FitLab.Core.Entidades;

public class Sesion
{
    // El ID lo asigna la base de datos (EF Core)
    public int ID { get; private set; }

    public int ClienteId { get; private set; } // Clave foránea hacia Cliente

    public Cliente Cliente { get; private set; }

    public DateTime Inicio { get; private set; }

    public DateTime? Fin { get; private set; } // null mientras la sesión está abierta

    // Una sesión está activa mientras no tenga fecha de fin
    public bool Activa => Fin == null;

    //**************
    // CONSTRUCTOR
    //**************
    public Sesion(Cliente cliente)
    {
        Cliente = cliente;

        Inicio = DateTime.Now;
    }

    // Constructor privado vacío que EF Core usa para crear la entidad desde la base de datos
    private Sesion()
    {
        Cliente = null!;
    }

    // Cierra la sesión guardando el momento en que terminó
    public void Cerrar()
    {
        Fin = DateTime.Now;
    }
}
