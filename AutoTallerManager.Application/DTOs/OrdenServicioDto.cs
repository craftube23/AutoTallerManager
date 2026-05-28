using AutoTallerManager.Domain.Enums;

namespace AutoTallerManager.Application.DTOs;

public class OrdenServicioDto
{
    public Guid Id { get; set; }
    public Guid VehiculoId { get; set; }
    public Guid MecanicoId { get; set; }
    public TipoServicio TipoServicio { get; set; }
    public EstadoOrden Estado { get; set; }
    public DateTime FechaIngreso { get; set; }
    public DateTime FechaEstimadaEntrega { get; set; }
    public string Observaciones { get; set; } = string.Empty;
}

public class CrearOrdenServicioDto
{
    public Guid VehiculoId { get; set; }
    public Guid MecanicoId { get; set; }
    public TipoServicio TipoServicio { get; set; }
    public string Observaciones { get; set; } = string.Empty;
}

public class ActualizarOrdenDto
{
    public EstadoOrden Estado { get; set; }
    public string Observaciones { get; set; } = string.Empty;
}