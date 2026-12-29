using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitLab.Infraestructura.Configuraciones;

// Configura la tabla de Usuarios con Fluent API
public class UsuarioConfiguracion : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        // Clave primaria
        builder.HasKey(u => u.ID);

        // El nombre de usuario es obligatorio, de máximo 50 caracteres y único
        builder.Property(u => u.NombreUsuario).IsRequired().HasMaxLength(50);
        builder.HasIndex(u => u.NombreUsuario).IsUnique();

        // El rol se guarda como texto en la base de datos
        builder.Property(u => u.Rol).HasConversion<string>();
    }
}
