namespace ProyectoAnalisisyModelado.Models;

// ColaboradorId = Persona.PersonaId. El nombre se obtiene desde Persona.
public class Colaborador
{
	public int ColaboradorId { get; set; }
	public DateTime? FechaIngreso { get; set; }
	public string? DescripcionProfesional { get; set; }
	public bool Activo { get; set; }
}
