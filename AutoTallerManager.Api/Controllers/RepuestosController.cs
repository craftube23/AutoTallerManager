using AutoTallerManager.Application.DTOs;
using AutoTallerManager.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoTallerManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RepuestosController : ControllerBase
{
    private readonly IRepuestoService _service;

    public RepuestosController(IRepuestoService service)
    {
        _service = service;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Mecanico,Recepcionista")]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var (items, total) = await _service.GetPagedAsync(pageNumber, pageSize);
        Response.Headers.Append("X-Total-Count", total.ToString());
        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Admin,Mecanico,Recepcionista")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var repuesto = await _service.GetByIdAsync(id);
        return repuesto is null ? NotFound() : Ok(repuesto);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Crear([FromBody] CrearRepuestoDto dto)
    {
        var repuesto = await _service.CrearAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = repuesto.Id }, repuesto);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Actualizar(Guid id, [FromBody] CrearRepuestoDto dto)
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