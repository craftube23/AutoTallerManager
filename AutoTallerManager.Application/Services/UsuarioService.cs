using AutoMapper;
using AutoTallerManager.Application.DTOs;
using AutoTallerManager.Application.Interfaces;
using AutoTallerManager.Domain.Entities;
using AutoTallerManager.Domain.Exceptions;
using AutoTallerManager.Domain.Interfaces;

namespace AutoTallerManager.Infrastructure.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly TokenService _tokenService;

    public UsuarioService(IUnitOfWork uow, IMapper mapper, TokenService tokenService)
    {
        _uow = uow;
        _mapper = mapper;
        _tokenService = tokenService;
    }

    public async Task<UsuarioDto?> GetByIdAsync(Guid id)
    {
        var usuario = await _uow.Usuarios.GetByIdAsync(id);
        return usuario is null ? null : _mapper.Map<UsuarioDto>(usuario);
    }

    public async Task<IEnumerable<UsuarioDto>> GetAllAsync()
    {
        var usuarios = await _uow.Usuarios.GetAllAsync();
        return _mapper.Map<IEnumerable<UsuarioDto>>(usuarios);
    }

    public async Task<TokenResponseDto> LoginAsync(LoginDto dto)
    {
        var (usuarios, _) = await _uow.Usuarios.GetPagedAsync(1, 1,
            u => u.Correo == dto.Correo);

        var usuario = usuarios.FirstOrDefault()
            ?? throw new DomainException("Credenciales inválidas.");

        if (!BCrypt.Net.BCrypt.Verify(dto.Password, usuario.PasswordHash))
            throw new DomainException("Credenciales inválidas.");

        return new TokenResponseDto
        {
            Token = _tokenService.GenerarToken(usuario),
            Nombre = usuario.Nombre,
            Rol = usuario.Rol.ToString()
        };
    }

    public async Task<UsuarioDto> CrearAsync(CrearUsuarioDto dto)
    {
        var usuario = _mapper.Map<Usuario>(dto);
        usuario.Id = Guid.NewGuid();
        usuario.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        await _uow.Usuarios.AddAsync(usuario);
        await _uow.CommitAsync();
        return _mapper.Map<UsuarioDto>(usuario);
    }

    public async Task EliminarAsync(Guid id)
    {
        var usuario = await _uow.Usuarios.GetByIdAsync(id)
            ?? throw new DomainException("Usuario no encontrado.");
        _uow.Usuarios.Delete(usuario);
        await _uow.CommitAsync();
    }
}