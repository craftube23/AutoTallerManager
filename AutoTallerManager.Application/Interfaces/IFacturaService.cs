using AutoTallerManager.Application.DTOs;

namespace AutoTallerManager.Application.Interfaces;

public interface IFacturaService
{
    Task<FacturaDto?> GetByIdAsync(Guid id);
    Task<FacturaDto?> GetByOrdenAsync(Guid ordenId);
    Task<(IEnumerable<FacturaDto> Items, int Total)> GetPagedAsync(int pageNumber, int pageSize);
    Task<FacturaDto> GenerarAsync(GenerarFacturaDto dto);
}