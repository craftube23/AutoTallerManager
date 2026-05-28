using AutoTallerManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoTallerManager.Infrastructure.Persistence.Configurations;

public class FacturaConfiguration : IEntityTypeConfiguration<Factura>
{
    public void Configure(EntityTypeBuilder<Factura> builder)
    {
        builder.HasKey(f => f.Id);
        builder.Property(f => f.ManoObra).HasColumnType("decimal(18,2)");
        builder.Property(f => f.TotalRepuestos).HasColumnType("decimal(18,2)");
        builder.Ignore(f => f.Total);
    }
}