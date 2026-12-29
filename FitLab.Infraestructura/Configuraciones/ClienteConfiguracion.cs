using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitLab.Infraestructura.Configuraciones;

// Configura la tabla de Clientes con Fluent API
public class ClienteConfiguracion : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        // Clave primaria
        builder.HasKey(c => c.ID);

        // El nombre es obligatorio y de máximo 100 caracteres
        builder.Property(c => c.nombre).IsRequired().HasMaxLength(100);

        // El teléfono es opcional y de máximo 20 caracteres
        builder.Property(c => c.telefono).HasMaxLength(20);

        // Los enums se guardan como texto en la base de datos
        builder.Property(c => c.Tipo).HasConversion<string>();
        builder.Property(c => c.rol).HasConversion<string>();

        // El descuento es calculado, no se guarda en la tabla
        builder.Ignore(c => c.descuento);
    }
}
