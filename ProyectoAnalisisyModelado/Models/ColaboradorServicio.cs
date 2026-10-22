namespace ProyectoAnalisisyModelado.Models;

// Servicios que cada colaborador puede atender (clave compuesta).
public class ColaboradorServicio
{
	public int ColaboradorId { get; set; }
	public int ServicioId { get; set; }
	public bool Activo { get; set; }
	public DateTime FechaAsignacion { get; set; }
}
