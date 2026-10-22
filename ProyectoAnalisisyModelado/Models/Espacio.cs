namespace ProyectoAnalisisyModelado.Models;

// SCRUM-27: espacios físicos del gimnasio (dbo.Espacio).
public class Espacio
{
	public short EspacioId { get; set; }
	public string Nombre { get; set; } = string.Empty;
	public string? Descripcion { get; set; }
	public short? CapacidadMaxima { get; set; }
	public bool Activo { get; set; }
}
