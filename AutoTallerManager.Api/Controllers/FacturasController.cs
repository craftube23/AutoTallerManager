using AutoTallerManager.Application.DTOs;
using AutoTallerManager.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoTallerManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FacturasController : ControllerBase
{
    private readonly IFacturaService _service;

    public FacturasController(IFacturaService service)
    {
        _service = service;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var (items, total) = await _service.GetPagedAsync(pageNumber, pageSize);
        Response.Headers.Append("X-Total-Count", total.ToString());
        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Admin,Mecanico")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var factura = await _service.GetByIdAsync(id);
        return factura is null ? NotFound() : Ok(factura);
    }

    [HttpGet("orden/{ordenId:guid}")]
    [Authorize(Roles = "Admin,Mecanico")]
    public async Task<IActionResult> GetByOrden(Guid ordenId)
    {
        var factura = await _service.GetByOrdenAsync(ordenId);
        return factura is null ? NotFound() : Ok(factura);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Mecanico")]
    public async Task<IActionResult> Generar([FromBody] GenerarFacturaDto dto)
    {
        var factura = await _service.GenerarAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = factura.Id }, factura);
    }
}