using AutoMapper;
using AutoTallerManager.Application.DTOs;
using AutoTallerManager.Application.Interfaces;
using AutoTallerManager.Domain.Entities;
using AutoTallerManager.Domain.Enums;
using AutoTallerManager.Domain.Exceptions;
using AutoTallerManager.Domain.Interfaces;

namespace AutoTallerManager.Application.Services;

public class FacturaService : IFacturaService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public FacturaService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<FacturaDto?> GetByIdAsync(Guid id)
    {
        var factura = await _uow.Facturas.GetByIdAsync(id);
        return factura is null ? null : _mapper.Map<FacturaDto>(factura);
    }

    public async Task<FacturaDto?> GetByOrdenAsync(Guid ordenId)
    {
        var (items, _) = await _uow.Facturas.GetPagedAsync(1, 1, f => f.OrdenServicioId == ordenId);
        var factura = items.FirstOrDefault();
        return factura is null ? null : _mapper.Map<FacturaDto>(factura);
    }

    public async Task<(IEnumerable<FacturaDto> Items, int Total)> GetPagedAsync(int pageNumber, int pageSize)
    {
        var (items, total) = await _uow.Facturas.GetPagedAsync(pageNumber, pageSize);
        return (_mapper.Map<IEnumerable<FacturaDto>>(items), total);
    }

    public async Task<FacturaDto> GenerarAsync(GenerarFacturaDto dto)
    {
        var orden = await _uow.OrdenesServicio.GetByIdAsync(dto.OrdenServicioId)
            ?? throw new DomainException("Orden no encontrada.");

        if (orden.Estado == EstadoOrden.Completada)
            throw new DomainException("La orden ya fue cerrada y facturada.");

        var (detalles, _) = await _uow.DetallesOrden.GetPagedAsync(1, 1000,
            d => d.OrdenServicioId == dto.OrdenServicioId);

        var totalRepuestos = detalles.Sum(d => d.Subtotal);

        var factura = new Factura
        {
            Id = Guid.NewGuid(),
            OrdenServicioId = dto.OrdenServicioId,
            ManoObra = dto.ManoObra,
            TotalRepuestos = totalRepuestos,
            FechaEmision = DateTime.UtcNow
        };

        orden.Estado = EstadoOrden.Completada;
        _uow.OrdenesServicio.Update(orden);
        await _uow.Facturas.AddAsync(factura);
        await _uow.CommitAsync();

        return _mapper.Map<FacturaDto>(factura);
    }
}