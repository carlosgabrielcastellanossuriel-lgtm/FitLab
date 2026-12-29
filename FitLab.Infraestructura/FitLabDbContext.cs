using Microsoft.EntityFrameworkCore;

namespace FitLab.Infraestructura;

// Contexto de base de datos de FitLab.
// Hereda de DbContext para EF Core y cumple la interfaz IUnidadDeTrabajo de Core.
public class FitLabDbContext : DbContext, IUnidadDeTrabajo
{
    // Cada DbSet representa una tabla de la base de datos
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Membresia> Membresias => Set<Membresia>();
    public DbSet<Pago> Pagos => Set<Pago>();
    public DbSet<Asistencia> Asistencias => Set<Asistencia>();
    public DbSet<Sesion> Sesiones => Set<Sesion>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    // El constructor recibe las opciones (incluida la cadena de conexión) desde afuera
    public FitLabDbContext(DbContextOptions<FitLabDbContext> options) : base(options)
    {
    }

    // Aplica todas las configuraciones IEntityTypeConfiguration de esta librería
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FitLabDbContext).Assembly);
    }

    // Confirma en la base de datos todos los cambios pendientes
    public Task Guardar() => SaveChangesAsync();
}
