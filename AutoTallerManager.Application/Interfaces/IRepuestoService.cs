using AutoTallerManager.Application.DTOs;

namespace AutoTallerManager.Application.Interfaces;

public interface IRepuestoService
{
    Task<RepuestoDto?> GetByIdAsync(Guid id);
    Task<(IEnumerable<RepuestoDto> Items, int Total)> GetPagedAsync(int pageNumber, int pageSize);
    Task<RepuestoDto> CrearAsync(CrearRepuestoDto dto);
    Task ActualizarAsync(Guid id, CrearRepuestoDto dto);
    Task EliminarAsync(Guid id);
}