using AutoMapper;
using AutoTallerManager.Application.DTOs;
using AutoTallerManager.Application.Interfaces;
using AutoTallerManager.Domain.Entities;
using AutoTallerManager.Domain.Exceptions;
using AutoTallerManager.Domain.Interfaces;

namespace AutoTallerManager.Application.Services;

public class RepuestoService : IRepuestoService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public RepuestoService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<RepuestoDto?> GetByIdAsync(Guid id)
    {
        var repuesto = await _uow.Repuestos.GetByIdAsync(id);
        return repuesto is null ? null : _mapper.Map<RepuestoDto>(repuesto);
    }

    public async Task<(IEnumerable<RepuestoDto> Items, int Total)> GetPagedAsync(int pageNumber, int pageSize)
    {
        var (items, total) = await _uow.Repuestos.GetPagedAsync(pageNumber, pageSize);
        return (_mapper.Map<IEnumerable<RepuestoDto>>(items), total);
    }

    public async Task<RepuestoDto> CrearAsync(CrearRepuestoDto dto)
    {
        var repuesto = _mapper.Map<Repuesto>(dto);
        repuesto.Id = Guid.NewGuid();
        await _uow.Repuestos.AddAsync(repuesto);
        await _uow.CommitAsync();
        return _mapper.Map<RepuestoDto>(repuesto);
    }

    public async Task ActualizarAsync(Guid id, CrearRepuestoDto dto)
    {
        var repuesto = await _uow.Repuestos.GetByIdAsync(id)
            ?? throw new DomainException("Repuesto no encontrado.");
        _mapper.Map(dto, repuesto);
        _uow.Repuestos.Update(repuesto);
        await _uow.CommitAsync();
    }

    public async Task EliminarAsync(Guid id)
    {
        var repuesto = await _uow.Repuestos.GetByIdAsync(id)
            ?? throw new DomainException("Repuesto no encontrado.");
        _uow.Repuestos.Delete(repuesto);
        await _uow.CommitAsync();
    }
}