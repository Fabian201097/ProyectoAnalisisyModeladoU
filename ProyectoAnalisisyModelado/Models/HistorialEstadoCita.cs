namespace ProyectoAnalisisyModelado.Models;

public class HistorialEstadoCita
{
	public long HistorialEstadoCitaId { get; set; }
	public long CitaId { get; set; }
	public byte EstadoCitaId { get; set; }
	public DateTime FechaCambio { get; set; }
	public string? UsuarioId { get; set; }
	public string? Observacion { get; set; }
}
