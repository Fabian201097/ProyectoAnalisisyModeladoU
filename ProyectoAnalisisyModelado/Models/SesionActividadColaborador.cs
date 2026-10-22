namespace ProyectoAnalisisyModelado.Models;

// Instructores asignados a una sesión (clave compuesta).
public class SesionActividadColaborador
{
	public long SesionActividadId { get; set; }
	public int ColaboradorId { get; set; }
	public bool EsResponsable { get; set; }

	public virtual SesionActividad Sesion { get; set; } = null!;
}
