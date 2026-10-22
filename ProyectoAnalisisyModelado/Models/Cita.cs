namespace ProyectoAnalisisyModelado.Models;

// SCRUM-26: cita de un cliente con un colaborador para un servicio.
// ClienteId y ColaboradorId apuntan a Persona.PersonaId (igual que Cliente).
public class Cita
{
	public long CitaId { get; set; }
	public int ClienteId { get; set; }
	public int ColaboradorId { get; set; }
	public int ServicioId { get; set; }
	public byte EstadoCitaId { get; set; }
	public DateTime FechaHoraInicio { get; set; }
	public DateTime FechaHoraFin { get; set; }
	public string? ObservacionCliente { get; set; }
	public string? MotivoCancelacion { get; set; }
	public DateTime FechaCreacion { get; set; }
	public DateTime? FechaModificacion { get; set; }

	public virtual EstadoCita Estado { get; set; } = null!;
	public virtual Servicio Servicio { get; set; } = null!;
}
