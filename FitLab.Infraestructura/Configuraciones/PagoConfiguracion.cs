using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitLab.Infraestructura.Configuraciones;

// Configura la tabla de Pagos con Fluent API
public class PagoConfiguracion : IEntityTypeConfiguration<Pago>
{
    public void Configure(EntityTypeBuilder<Pago> builder)
    {
        // Clave primaria
        builder.HasKey(p => p.ID);

        // Precisión del monto pagado
        builder.Property(p => p.monto_pagado).HasPrecision(18, 2);

        // Relación: cada pago pertenece a una membresía
        builder.HasOne(p => p.membresia)
               .WithMany()
               .HasForeignKey(p => p.MembresiaId);
    }
}
