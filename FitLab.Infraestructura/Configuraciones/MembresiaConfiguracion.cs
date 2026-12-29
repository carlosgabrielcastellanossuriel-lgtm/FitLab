using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitLab.Infraestructura.Configuraciones;

// Configura la tabla de Membresias con Fluent API
public class MembresiaConfiguracion : IEntityTypeConfiguration<Membresia>
{
    public void Configure(EntityTypeBuilder<Membresia> builder)
    {
        // Clave primaria
        builder.HasKey(m => m.ID);

        // Los enums se guardan como texto en la base de datos
        builder.Property(m => m.Tipo).HasConversion<string>();
        builder.Property(m => m.Estado).HasConversion<string>();

        // Precisión del descuento (hasta 999.99)
        builder.Property(m => m.descuento).HasPrecision(5, 2);

        // La tarifa, EstaVigente y Semaforo son calculadas, no se guardan en la tabla
        builder.Ignore(m => m.tarifa);
        builder.Ignore(m => m.EstaVigente);
        builder.Ignore(m => m.Semaforo);

        // Relación uno a uno: una membresía pertenece a un cliente
        // y el cliente tiene como máximo una membresía
        builder.HasOne(m => m.Propietario)
               .WithOne(c => c.Membresia_cliente)
               .HasForeignKey<Membresia>(m => m.ClienteId);
    }
}
