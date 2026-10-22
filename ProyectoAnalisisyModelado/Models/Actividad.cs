namespace ProyectoAnalisisyModelado.Models;

// SCRUM-29: catálogo de actividades y clases grupales (dbo.Actividad).
public class Actividad
{
	public int ActividadId { get; set; }
	public string Nombre { get; set; } = string.Empty;
	public string? Descripcion { get; set; }
	public short? DuracionMinutos { get; set; }
	public bool Activo { get; set; }
	public DateTime FechaCreacion { get; set; }
	public DateTime? FechaModificacion { get; set; }
}
