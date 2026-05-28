using AutoTallerManager.Domain.Enums;

namespace AutoTallerManager.Domain.Entities;

public class OrdenServicio
{
    public Guid Id { get; set; }
    public Guid VehiculoId { get; set; }
    public Guid MecanicoId { get; set; }
    public TipoServicio TipoServicio { get; set; }
    public EstadoOrden Estado { get; set; }
    public DateTime FechaIngreso { get; set; }
    public DateTime FechaEstimadaEntrega { get; set; }
    public string Observaciones { get; set; } = string.Empty;

    public Vehiculo Vehiculo { get; set; } = null!;
    public Usuario Mecanico { get; set; } = null!;
    public ICollection<DetalleOrden> Detalles { get; set; } = new List<DetalleOrden>();
    public Factura? Factura { get; set; }
}