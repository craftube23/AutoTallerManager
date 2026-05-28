using AutoTallerManager.Application.DTOs;

namespace AutoTallerManager.Application.Interfaces;

public interface IOrdenServicioService
{
    Task<OrdenServicioDto?> GetByIdAsync(Guid id);
    Task<(IEnumerable<OrdenServicioDto> Items, int Total)> GetPagedAsync(int pageNumber, int pageSize);
    Task<OrdenServicioDto> CrearAsync(CrearOrdenServicioDto dto);
    Task ActualizarConTrabajoAsync(Guid id, ActualizarOrdenDto dto);
    Task AgregarDetalleAsync(Guid ordenId, AgregarDetalleOrdenDto dto);
    Task CancelarAsync(Guid id);
}