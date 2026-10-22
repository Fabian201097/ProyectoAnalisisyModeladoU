namespace ProyectoAnalisisyModelado.Models;

// Período en el que un colaborador no está disponible (vacaciones, permisos...).
public class BloqueoHorario
{
	public int BloqueoHorarioId { get; set; }
	public int ColaboradorId { get; set; }
	public DateTime FechaInicio { get; set; }
	public DateTime FechaFin { get; set; }
	public string? Motivo { get; set; }
	public bool Activo { get; set; }
	public DateTime FechaCreacion { get; set; }
}
