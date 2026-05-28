using AutoMapper;
using AutoTallerManager.Application.DTOs;
using AutoTallerManager.Application.Interfaces;
using AutoTallerManager.Domain.Entities;
using AutoTallerManager.Domain.Exceptions;
using AutoTallerManager.Domain.Interfaces;

namespace AutoTallerManager.Application.Services;

public class VehiculoService : IVehiculoService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public VehiculoService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<VehiculoDto?> GetByIdAsync(Guid id)
    {
        var v = await _uow.Vehiculos.GetByIdAsync(id);
        return v is null ? null : _mapper.Map<VehiculoDto>(v);
    }

    public async Task<VehiculoDto?> GetByVINAsync(string vin)
    {
        var (items, _) = await _uow.Vehiculos.GetPagedAsync(1, 1, v => v.VIN == vin);
        var v = items.FirstOrDefault();
        return v is null ? null : _mapper.Map<VehiculoDto>(v);
    }

    public async Task<(IEnumerable<VehiculoDto> Items, int Total)> GetPagedAsync(
        int pageNumber, int pageSize, Guid? clienteId = null)
    {
        var (items, total) = await _uow.Vehiculos.GetPagedAsync(
            pageNumber, pageSize,
            clienteId.HasValue ? v => v.ClienteId == clienteId.Value : null);
        return (_mapper.Map<IEnumerable<VehiculoDto>>(items), total);
    }

    public async Task<VehiculoDto> CrearAsync(CrearVehiculoDto dto)
    {
        var vehiculo = _mapper.Map<Vehiculo>(dto);
        vehiculo.Id = Guid.NewGuid();
        await _uow.Vehiculos.AddAsync(vehiculo);
        await _uow.CommitAsync();
        return _mapper.Map<VehiculoDto>(vehiculo);
    }

    public async Task ActualizarAsync(Guid id, CrearVehiculoDto dto)
    {
        var vehiculo = await _uow.Vehiculos.GetByIdAsync(id)
            ?? throw new DomainException("Vehículo no encontrado.");
        _mapper.Map(dto, vehiculo);
        _uow.Vehiculos.Update(vehiculo);
        await _uow.CommitAsync();
    }

    public async Task EliminarAsync(Guid id)
    {
        var vehiculo = await _uow.Vehiculos.GetByIdAsync(id)
            ?? throw new DomainException("Vehículo no encontrado.");

        var (ordenes, total) = await _uow.OrdenesServicio.GetPagedAsync(1, 1,
            o => o.VehiculoId == id);

        if (total > 0)
            throw new DomainException("No se puede eliminar un vehículo con órdenes asociadas.");

        _uow.Vehiculos.Delete(vehiculo);
        await _uow.CommitAsync();
    }
}