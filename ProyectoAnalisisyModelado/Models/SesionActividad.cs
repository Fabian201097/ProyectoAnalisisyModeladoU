namespace ProyectoAnalisisyModelado.Models;

// SCRUM-29: una clase concreta de una actividad (fecha, espacio y cupo).
public class SesionActividad
{
	public long SesionActividadId { get; set; }
	public int ActividadId { get; set; }
	public byte EstadoSesionActividadId { get; set; }
	public short? EspacioId { get; set; }
	public DateTime FechaHoraInicio { get; set; }
	public DateTime FechaHoraFin { get; set; }
	public short CupoMaximo { get; set; }
	public string? Observacion { get; set; }
	public DateTime FechaCreacion { get; set; }
	public DateTime? FechaModificacion { get; set; }

	public virtual Actividad Actividad { get; set; } = null!;
	public virtual EstadoSesionActividad Estado { get; set; } = null!;
	public virtual Espacio? Espacio { get; set; }
	public virtual ICollection<SesionActividadColaborador> Colaboradores { get; set; }
		= new List<SesionActividadColaborador>();
}
