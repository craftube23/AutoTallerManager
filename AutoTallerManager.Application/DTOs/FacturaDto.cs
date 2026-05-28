namespace AutoTallerManager.Application.DTOs;

public class FacturaDto
{
    public Guid Id { get; set; }
    public Guid OrdenServicioId { get; set; }
    public decimal ManoObra { get; set; }
    public decimal TotalRepuestos { get; set; }
    public decimal Total { get; set; }
    public DateTime FechaEmision { get; set; }
}

public class GenerarFacturaDto
{
    public Guid OrdenServicioId { get; set; }
    public decimal ManoObra { get; set; }
}
