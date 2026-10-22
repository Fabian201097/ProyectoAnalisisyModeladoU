namespace ProyectoAnalisisyModelado.Models;

public class HistorialEstadoInscripcion
{
	public long HistorialEstadoInscripcionId { get; set; }
	public long InscripcionActividadId { get; set; }
	public byte EstadoInscripcionActividadId { get; set; }
	public DateTime FechaCambio { get; set; }
	public string? UsuarioId { get; set; }
	public string? Observacion { get; set; }
}
