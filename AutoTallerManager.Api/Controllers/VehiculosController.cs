using AutoTallerManager.Application.DTOs;
using AutoTallerManager.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoTallerManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class VehiculosController : ControllerBase
{
    private readonly IVehiculoService _service;

    public VehiculosController(IVehiculoService service)
    {
        _service = service;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Recepcionista,Mecanico")]
    public async Task<IActionResult> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] Guid? clienteId = null)
    {
        var (items, total) = await _service.GetPagedAsync(pageNumber, pageSize, clienteId);
        Response.Headers.Append("X-Total-Count", total.ToString());
        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Admin,Recepcionista,Mecanico")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var vehiculo = await _service.GetByIdAsync(id);
        return vehiculo is null ? NotFound() : Ok(vehiculo);
    }

    [HttpGet("vin/{vin}")]
    [Authorize(Roles = "Admin,Recepcionista,Mecanico")]
    public async Task<IActionResult> GetByVIN(string vin)
    {
        var vehiculo = await _service.GetByVINAsync(vin);
        return vehiculo is null ? NotFound() : Ok(vehiculo);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Recepcionista")]
    public async Task<IActionResult> Crear([FromBody] CrearVehiculoDto dto)
    {
        var vehiculo = await _service.CrearAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = vehiculo.Id }, vehiculo);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,Recepcionista")]
    public async Task<IActionResult> Actualizar(Guid id, [FromBody] CrearVehiculoDto dto)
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