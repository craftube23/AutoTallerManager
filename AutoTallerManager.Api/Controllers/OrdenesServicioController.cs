using AutoTallerManager.Application.DTOs;
using AutoTallerManager.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoTallerManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdenesServicioController : ControllerBase
{
    private readonly IOrdenServicioService _service;

    public OrdenesServicioController(IOrdenServicioService service)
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
        var orden = await _service.GetByIdAsync(id);
        return orden is null ? NotFound() : Ok(orden);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Recepcionista")]
    public async Task<IActionResult> Crear([FromBody] CrearOrdenServicioDto dto)
    {
        var orden = await _service.CrearAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = orden.Id }, orden);
    }

    [HttpPut("{id:guid}/trabajo")]
    [Authorize(Roles = "Admin,Mecanico")]
    public async Task<IActionResult> ActualizarTrabajo(Guid id, [FromBody] ActualizarOrdenDto dto)
    {
        await _service.ActualizarConTrabajoAsync(id, dto);
        return NoContent();
    }

    [HttpPost("{id:guid}/detalle")]
    [Authorize(Roles = "Admin,Mecanico")]
    public async Task<IActionResult> AgregarDetalle(Guid id, [FromBody] AgregarDetalleOrdenDto dto)
    {
        await _service.AgregarDetalleAsync(id, dto);
        return NoContent();
    }

    [HttpPut("{id:guid}/cancelar")]
    [Authorize(Roles = "Admin,Recepcionista")]
    public async Task<IActionResult> Cancelar(Guid id)
    {
        await _service.CancelarAsync(id);
        return NoContent();
    }
}