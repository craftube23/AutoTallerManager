namespace AutoTallerManager.Domain.Entities;

public class DetalleOrden
{
    public Guid Id { get; set; }
    public Guid OrdenServicioId { get; set; }
    public Guid RepuestoId { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal => Cantidad * PrecioUnitario;

    public OrdenServicio OrdenServicio { get; set; } = null!;
    public Repuesto Repuesto { get; set; } = null!;
}