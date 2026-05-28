using AutoMapper;
using AutoTallerManager.Application.DTOs;
using AutoTallerManager.Application.Interfaces;
using AutoTallerManager.Domain.Entities;
using AutoTallerManager.Domain.Exceptions;
using AutoTallerManager.Domain.Interfaces;

namespace AutoTallerManager.Application.Services;

public class ClienteService : IClienteService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public ClienteService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<ClienteDto?> GetByIdAsync(Guid id)
    {
        var cliente = await _uow.Clientes.GetByIdAsync(id);
        return cliente is null ? null : _mapper.Map<ClienteDto>(cliente);
    }

    public async Task<(IEnumerable<ClienteDto> Items, int Total)> GetPagedAsync(int pageNumber, int pageSize)
    {
        var (items, total) = await _uow.Clientes.GetPagedAsync(pageNumber, pageSize);
        return (_mapper.Map<IEnumerable<ClienteDto>>(items), total);
    }

    public async Task<ClienteDto> CrearAsync(CrearClienteDto dto)
    {
        var cliente = _mapper.Map<Cliente>(dto);
        cliente.Id = Guid.NewGuid();
        await _uow.Clientes.AddAsync(cliente);
        await _uow.CommitAsync();
        return _mapper.Map<ClienteDto>(cliente);
    }

    public async Task<ClienteDto> RegistrarConVehiculoAsync(CrearClienteDto clienteDto, CrearVehiculoDto vehiculoDto)
    {
        var cliente = _mapper.Map<Cliente>(clienteDto);
        cliente.Id = Guid.NewGuid();

        var vehiculo = _mapper.Map<Vehiculo>(vehiculoDto);
        vehiculo.Id = Guid.NewGuid();
        vehiculo.ClienteId = cliente.Id;

        await _uow.Clientes.AddAsync(cliente);
        await _uow.Vehiculos.AddAsync(vehiculo);
        await _uow.CommitAsync();

        return _mapper.Map<ClienteDto>(cliente);
    }

    public async Task ActualizarAsync(Guid id, CrearClienteDto dto)
    {
        var cliente = await _uow.Clientes.GetByIdAsync(id)
            ?? throw new DomainException("Cliente no encontrado.");
        _mapper.Map(dto, cliente);
        _uow.Clientes.Update(cliente);
        await _uow.CommitAsync();
    }

    public async Task EliminarAsync(Guid id)
    {
        var cliente = await _uow.Clientes.GetByIdAsync(id)
            ?? throw new DomainException("Cliente no encontrado.");

        var (ordenes, total) = await _uow.OrdenesServicio.GetPagedAsync(1, 1,
            o => o.Vehiculo.ClienteId == id);

        if (total > 0)
            throw new DomainException("No se puede eliminar un cliente con órdenes de servicio asociadas.");

        _uow.Clientes.Delete(cliente);
        await _uow.CommitAsync();
    }
}