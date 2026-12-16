using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitLab.Infraestructura.Configuraciones;

// Configura la tabla de Asistencias con Fluent API
public class AsistenciaConfiguracion : IEntityTypeConfiguration<Asistencia>
{
    public void Configure(EntityTypeBuilder<Asistencia> builder)
    {
        // Clave primaria
        builder.HasKey(a => a.ID);

        // Relación: cada asistencia corresponde a un cliente
        builder.HasOne<Cliente>()
               .WithMany()
               .HasForeignKey(a => a.IdCliente);
    }
}
