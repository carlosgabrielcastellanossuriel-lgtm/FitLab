namespace FitLab.Core.Entidades;

public class Asistencia
{
    // El ID lo asigna la base de datos (EF Core)
    public int ID { get; private set; }

    public DateTime fecha {get; private set;}

    public int IdCliente { get; private set; }

    public Asistencia(int idCliente)
    {
        fecha = DateTime.Now;

        this.IdCliente = idCliente;
    }

    // Constructor privado vacío que EF Core usa para crear la entidad desde la base de datos
    private Asistencia()
    {
    }

    public override string ToString()
    {
        return $"ID: {IdCliente} || {fecha}";
    }
}
