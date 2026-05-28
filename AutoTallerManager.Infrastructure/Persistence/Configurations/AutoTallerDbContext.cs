using AutoTallerManager.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AutoTallerManager.Infrastructure.Persistence;

public class AutoTallerDbContext : DbContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AutoTallerDbContext(
        DbContextOptions<AutoTallerDbContext> options,
        IHttpContextAccessor httpContextAccessor) : base(options)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Vehiculo> Vehiculos => Set<Vehiculo>();
    public DbSet<OrdenServicio> OrdenesServicio => Set<OrdenServicio>();
    public DbSet<Repuesto> Repuestos => Set<Repuesto>();
    public DbSet<DetalleOrden> DetallesOrden => Set<DetalleOrden>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Factura> Facturas => Set<Factura>();
    public DbSet<Auditoria> Auditorias => Set<Auditoria>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AutoTallerDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var usuarioActual = _httpContextAccessor.HttpContext?.User?.FindFirst("email")?.Value ?? "Sistema";
        var auditorias = new List<Auditoria>();

        foreach (var entry in ChangeTracker.Entries()
            .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted))
        {
            var accion = entry.State switch
            {
                EntityState.Added => "Creación",
                EntityState.Modified => "Actualización",
                EntityState.Deleted => "Eliminación",
                _ => "Desconocido"
            };

            auditorias.Add(new Auditoria
            {
                Id = Guid.NewGuid(),
                Entidad = entry.Entity.GetType().Name,
                Accion = accion,
                Usuario = usuarioActual,
                Fecha = DateTime.UtcNow
            });
        }

        var result = await base.SaveChangesAsync(cancellationToken);

        if (auditorias.Any())
        {
            await Auditorias.AddRangeAsync(auditorias, cancellationToken);
            await base.SaveChangesAsync(cancellationToken);
        }

        return result;
    }
}