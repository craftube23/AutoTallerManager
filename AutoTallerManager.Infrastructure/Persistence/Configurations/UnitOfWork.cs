using AutoTallerManager.Domain.Entities;
using AutoTallerManager.Domain.Interfaces;
using AutoTallerManager.Infrastructure.Persistence;

namespace AutoTallerManager.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AutoTallerDbContext _context;

    public IGenericRepository<Cliente> Clientes { get; }
    public IGenericRepository<Vehiculo> Vehiculos { get; }
    public IGenericRepository<OrdenServicio> OrdenesServicio { get; }
    public IGenericRepository<Repuesto> Repuestos { get; }
    public IGenericRepository<DetalleOrden> DetallesOrden { get; }
    public IGenericRepository<Factura> Facturas { get; }
    public IGenericRepository<Usuario> Usuarios { get; }
    public IGenericRepository<Auditoria> Auditorias { get; }

    public UnitOfWork(AutoTallerDbContext context)
    {
        _context = context;
        Clientes = new GenericRepository<Cliente>(context);
        Vehiculos = new GenericRepository<Vehiculo>(context);
        OrdenesServicio = new GenericRepository<OrdenServicio>(context);
        Repuestos = new GenericRepository<Repuesto>(context);
        DetallesOrden = new GenericRepository<DetalleOrden>(context);
        Facturas = new GenericRepository<Factura>(context);
        Usuarios = new GenericRepository<Usuario>(context);
        Auditorias = new GenericRepository<Auditoria>(context);
    }

    public async Task<int> CommitAsync() =>
        await _context.SaveChangesAsync();

    public void Dispose() =>
        _context.Dispose();
}