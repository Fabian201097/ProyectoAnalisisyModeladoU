namespace ProyectoAnalisisyModelado.Models;

// SCRUM-27: horario semanal de atención de un colaborador.
// DiaSemana: 1 = lunes ... 7 = domingo (ver DiasSemana en Infrastructure).
public class HorarioColaborador
{
	public int HorarioColaboradorId { get; set; }
	public int ColaboradorId { get; set; }
	public byte DiaSemana { get; set; }
	public TimeSpan HoraInicio { get; set; }
	public TimeSpan HoraFin { get; set; }
	public DateTime? VigenteDesde { get; set; }
	public DateTime? VigenteHasta { get; set; }
	public bool Activo { get; set; }
}
