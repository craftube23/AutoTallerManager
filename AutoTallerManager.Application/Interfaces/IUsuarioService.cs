using AutoTallerManager.Application.DTOs;

namespace AutoTallerManager.Application.Interfaces;

public interface IUsuarioService
{
    Task<UsuarioDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<UsuarioDto>> GetAllAsync();
    Task<TokenResponseDto> LoginAsync(LoginDto dto);
    Task<UsuarioDto> CrearAsync(CrearUsuarioDto dto);
    Task EliminarAsync(Guid id);
}