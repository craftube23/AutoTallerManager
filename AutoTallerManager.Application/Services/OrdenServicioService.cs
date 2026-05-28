using AutoMapper;
using AutoTallerManager.Application.DTOs;
using AutoTallerManager.Application.Interfaces;
using AutoTallerManager.Domain.Entities;
using AutoTallerManager.Domain.Enums;
using AutoTallerManager.Domain.Exceptions;
using AutoTallerManager.Domain.Interfaces;

namespace AutoTallerManager.Application.Services;

public class OrdenServicioService : IOrdenServicioService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public OrdenServicioService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<OrdenServicioDto?> GetByIdAsync(Guid id)
    {
        var orden = await _uow.OrdenesServicio.GetByIdAsync(id);
        return orden is null ? null : _mapper.Map<OrdenServicioDto>(orden);
    }

    public async Task<(IEnumerable<OrdenServicioDto> Items, int Total)> GetPagedAsync(int pageNumber, int pageSize)
    {
        var (items, total) = await _uow.OrdenesServicio.GetPagedAsync(pageNumber, pageSize);
        return (_mapper.Map<IEnumerable<OrdenServicioDto>>(items), total);
    }

    public async Task<OrdenServicioDto> CrearAsync(CrearOrdenServicioDto dto)
    {
        // Regla: no puede haber orden activa para el mismo vehículo
        var (ordenesActivas, total) = await _uow.OrdenesServicio.GetPagedAsync(1, 1,
            o => o.VehiculoId == dto.VehiculoId &&
                 (o.Estado == EstadoOrden.Pendiente || o.Estado == EstadoOrden.EnProceso));

        if (total > 0)
            throw new DomainException("El vehículo ya tiene una orden de servicio activa.");

        // Calcular fecha estimada según tipo de servicio
        var diasEstimados = dto.TipoServicio switch
        {
            TipoServicio.Diagnostico => 1,
            TipoServicio.Mantenimiento => 2,
            TipoServicio.Reparacion => 5,
            _ => 3
        };

        var orden = new OrdenServicio
        {
            Id = Guid.NewGuid(),
            VehiculoId = dto.VehiculoId,
            MecanicoId = dto.MecanicoId,
            TipoServicio = dto.TipoServicio,
            Estado = EstadoOrden.Pendiente,
            FechaIngreso = DateTime.UtcNow,
            FechaEstimadaEntrega = DateTime.UtcNow.AddDays(diasEstimados),
            Observaciones = dto.Observaciones
        };

        await _uow.OrdenesServicio.AddAsync(orden);
        await _uow.CommitAsync();
        return _mapper.Map<OrdenServicioDto>(orden);
    }

    public async Task ActualizarConTrabajoAsync(Guid id, ActualizarOrdenDto dto)
    {
        var orden = await _uow.OrdenesServicio.GetByIdAsync(id)
            ?? throw new DomainException("Orden no encontrada.");

        orden.Estado = dto.Estado;
        orden.Observaciones = dto.Observaciones;
        _uow.OrdenesServicio.Update(orden);
        await _uow.CommitAsync();
    }

    public async Task AgregarDetalleAsync(Guid ordenId, AgregarDetalleOrdenDto dto)
    {
        var orden = await _uow.OrdenesServicio.GetByIdAsync(ordenId)
            ?? throw new DomainException("Orden no encontrada.");

        var repuesto = await _uow.Repuestos.GetByIdAsync(dto.RepuestoId)
            ?? throw new DomainException("Repuesto no encontrado.");

        if (repuesto.Stock < dto.Cantidad)
            throw new DomainException($"Stock insuficiente. Disponible: {repuesto.Stock}");

        var detalle = new DetalleOrden
        {
            Id = Guid.NewGuid(),
            OrdenServicioId = ordenId,
            RepuestoId = dto.RepuestoId,
            Cantidad = dto.Cantidad,
            PrecioUnitario = repuesto.PrecioUnitario
        };

        repuesto.Stock -= dto.Cantidad;
        _uow.Repuestos.Update(repuesto);
        await _uow.DetallesOrden.AddAsync(detalle);
        await _uow.CommitAsync();
    }

    public async Task CancelarAsync(Guid id)
    {
        var orden = await _uow.OrdenesServicio.GetByIdAsync(id)
            ?? throw new DomainException("Orden no encontrada.");

        if (orden.Estado == EstadoOrden.Completada)
            throw new DomainException("No se puede cancelar una orden ya completada.");

        orden.Estado = EstadoOrden.Cancelada;
        _uow.OrdenesServicio.Update(orden);
        await _uow.CommitAsync();
    }
}