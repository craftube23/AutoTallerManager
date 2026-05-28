using AutoTallerManager.Application.DTOs;

namespace AutoTallerManager.Application.Interfaces;

public interface IClienteService
{
    Task<ClienteDto?> GetByIdAsync(Guid id);
    Task<(IEnumerable<ClienteDto> Items, int Total)> GetPagedAsync(int pageNumber, int pageSize);
    Task<ClienteDto> RegistrarConVehiculoAsync(CrearClienteDto clienteDto, CrearVehiculoDto vehiculoDto);
    Task<ClienteDto> CrearAsync(CrearClienteDto dto);
    Task ActualizarAsync(Guid id, CrearClienteDto dto);
    Task EliminarAsync(Guid id);
}