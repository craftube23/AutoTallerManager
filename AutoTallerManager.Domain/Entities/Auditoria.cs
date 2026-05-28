namespace AutoTallerManager.Domain.Entities;

public class Auditoria
{
    public Guid Id { get; set; }
    public string Entidad { get; set; } = string.Empty;
    public string Accion { get; set; } = string.Empty;
    public string Usuario { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
}