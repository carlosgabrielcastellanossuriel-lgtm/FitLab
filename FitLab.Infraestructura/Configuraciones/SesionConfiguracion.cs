using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitLab.Infraestructura.Configuraciones;

// Configura la tabla de Sesiones con Fluent API
public class SesionConfiguracion : IEntityTypeConfiguration<Sesion>
{
    public void Configure(EntityTypeBuilder<Sesion> builder)
    {
        // Clave primaria
        builder.HasKey(s => s.ID);

        // Relación: cada sesión pertenece a un cliente
        builder.HasOne(s => s.Cliente)
               .WithMany()
               .HasForeignKey(s => s.ClienteId);

        // Activa es una propiedad calculada, no se guarda en la tabla
        builder.Ignore(s => s.Activa);
    }
}
