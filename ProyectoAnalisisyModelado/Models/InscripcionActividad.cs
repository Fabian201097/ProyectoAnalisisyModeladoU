namespace ProyectoAnalisisyModelado.Models;

// SCRUM-30: inscripción de un cliente a una sesión de actividad grupal.
public class InscripcionActividad
{
	public long InscripcionActividadId { get; set; }
	public long SesionActividadId { get; set; }
	public int ClienteId { get; set; }
	public byte EstadoInscripcionActividadId { get; set; }
	public DateTime FechaInscripcion { get; set; }
	public DateTime? FechaModificacion { get; set; }
	public string? Observacion { get; set; }

	public virtual SesionActividad Sesion { get; set; } = null!;
	public virtual EstadoInscripcionActividad Estado { get; set; } = null!;
}
