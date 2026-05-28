using AutoTallerManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoTallerManager.Infrastructure.Persistence.Configurations;

public class VehiculoConfiguration : IEntityTypeConfiguration<Vehiculo>
{
    public void Configure(EntityTypeBuilder<Vehiculo> builder)
    {
        builder.HasKey(v => v.Id);
        builder.Property(v => v.Marca).IsRequired().HasMaxLength(100);
        builder.Property(v => v.Modelo).IsRequired().HasMaxLength(100);
        builder.Property(v => v.VIN).IsRequired().HasMaxLength(17);
        builder.HasIndex(v => v.VIN).IsUnique();

        builder.HasMany(v => v.OrdenesServicio)
               .WithOne(o => o.Vehiculo)
               .HasForeignKey(o => o.VehiculoId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}