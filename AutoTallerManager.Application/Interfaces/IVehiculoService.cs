using AutoTallerManager.Application.DTOs;

namespace AutoTallerManager.Application.Interfaces;

public interface IVehiculoService
{
    Task<VehiculoDto?> GetByIdAsync(Guid id);
    Task<VehiculoDto?> GetByVINAsync(string vin);
    Task<(IEnumerable<VehiculoDto> Items, int Total)> GetPagedAsync(int pageNumber, int pageSize, Guid? clienteId = null);
    Task<VehiculoDto> CrearAsync(CrearVehiculoDto dto);
    Task ActualizarAsync(Guid id, CrearVehiculoDto dto);
    Task EliminarAsync(Guid id);
}