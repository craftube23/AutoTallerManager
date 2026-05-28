namespace AutoTallerManager.Application.DTOs;

public class DetalleOrdenDto
{
    public Guid Id { get; set; }
    public Guid OrdenServicioId { get; set; }
    public Guid RepuestoId { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
}

public class AgregarDetalleOrdenDto
{
    public Guid RepuestoId { get; set; }
    public int Cantidad { get; set; }
}