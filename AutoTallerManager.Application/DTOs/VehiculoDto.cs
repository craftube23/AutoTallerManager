namespace AutoTallerManager.Application.DTOs;

public class VehiculoDto
{
    public Guid Id { get; set; }
    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public int Año { get; set; }
    public string VIN { get; set; } = string.Empty;
    public int Kilometraje { get; set; }
    public Guid ClienteId { get; set; }
}

public class CrearVehiculoDto
{
    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public int Año { get; set; }
    public string VIN { get; set; } = string.Empty;
    public int Kilometraje { get; set; }
    public Guid ClienteId { get; set; }
}