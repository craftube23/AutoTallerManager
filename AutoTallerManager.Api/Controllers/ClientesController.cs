using AutoTallerManager.Application.DTOs;
using AutoTallerManager.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoTallerManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _service;

    public ClientesController(IClienteService service)
    {
        _service = service;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Recepcionista,Mecanico")]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var (items, total) = await _service.GetPagedAsync(pageNumber, pageSize);
        Response.Headers.Append("X-Total-Count", total.ToString());
        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Admin,Recepcionista,Mecanico")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var cliente = await _service.GetByIdAsync(id);
        return cliente is null ? NotFound() : Ok(cliente);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Recepcionista")]
    public async Task<IActionResult> Crear([FromBody] CrearClienteDto dto)
    {
        var cliente = await _service.CrearAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = cliente.Id }, cliente);
    }

    [HttpPost("con-vehiculo")]
    [Authorize(Roles = "Admin,Recepcionista")]
    public async Task<IActionResult> CrearConVehiculo(
        [FromBody] RegistrarClienteConVehiculoRequest request)
    {
        var cliente = await _service.RegistrarConVehiculoAsync(request.Cliente, request.Vehiculo);
        return CreatedAtAction(nameof(GetById), new { id = cliente.Id }, cliente);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,Recepcionista")]
    public async Task<IActionResult> Actualizar(Guid id, [FromBody] CrearClienteDto dto)
    {
        await _service.ActualizarAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Eliminar(Guid id)
    {
        await _service.EliminarAsync(id);
        return NoContent();
    }
}

public class RegistrarClienteConVehiculoRequest
{
    public CrearClienteDto Cliente { get; set; } = null!;
    public CrearVehiculoDto Vehiculo { get; set; } = null!;
}