namespace ProyectoAnalisisyModelado.Models;

public class RegistroProgresoFisico
{
    public long RegistroProgresoFisicoId { get; set; }
    public int ClienteId { get; set; }
    public DateTime FechaRegistro { get; set; }
    public string? UsuarioId { get; set; }
    public string? Observacion { get; set; }
    public ICollection<DetalleProgresoFisico> Detalles { get; set; } = new List<DetalleProgresoFisico>();
}