namespace AutoTallerManager.Domain.Entities;

public class Factura
{
    public Guid Id { get; set; }
    public Guid OrdenServicioId { get; set; }
    public decimal ManoObra { get; set; }
    public decimal TotalRepuestos { get; set; }
    public decimal Total => ManoObra + TotalRepuestos;
    public DateTime FechaEmision { get; set; }

    public OrdenServicio OrdenServicio { get; set; } = null!;
}