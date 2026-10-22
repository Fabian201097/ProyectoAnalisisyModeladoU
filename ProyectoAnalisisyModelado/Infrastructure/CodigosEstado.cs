using Microsoft.EntityFrameworkCore;
using ProyectoAnalisisyModelado.Data;
using ProyectoAnalisisyModelado.Models;

namespace ProyectoAnalisisyModelado.Infrastructure;

// Valores de los catálogos de WellnessHub_Dev (columna Codigo).
// Si en tu BD el código es distinto, cámbialo SOLO aquí.
// Para verlos: SELECT * FROM EstadoCita / EstadoSesionActividad / EstadoInscripcionActividad.
public static class CodigosEstado
{
	public const string CitaCancelada = "CANCELADA";
	public const string SesionProgramada = "PROGRAMADA";
	public const string SesionCancelada = "CANCELADA";
	public const string InscripcionCancelada = "CANCELADA";
}

// Convención de HorarioColaborador.DiaSemana: 1 = lunes ... 7 = domingo.
// Si tu BD usa 0-6 (domingo = 0), ajusta SOLO DesdeFecha y Todos.
public static class DiasSemana
{
	public static readonly (byte Valor, string Nombre)[] Todos =
	{
		(1, "Lunes"), (2, "Martes"), (3, "Miércoles"), (4, "Jueves"),
		(5, "Viernes"), (6, "Sábado"), (7, "Domingo")
	};

	public static byte DesdeFecha(DateTime fecha) =>
		fecha.DayOfWeek == DayOfWeek.Sunday ? (byte)7 : (byte)fecha.DayOfWeek;

	public static string Nombre(byte valor) =>
		Todos.FirstOrDefault(d => d.Valor == valor).Nombre ?? $"Día {valor}";
}

// Resuelve qué estado de inscripción usar según las banderas del catálogo,
// para no depender de los textos exactos de Codigo (salvo el de cancelación).
public sealed class EstadosInscripcion
{
	public EstadoInscripcionActividad? Confirmada { get; private set; }
	public EstadoInscripcionActividad? ListaEspera { get; private set; }
	public EstadoInscripcionActividad? Cancelada { get; private set; }

	public static async Task<EstadosInscripcion> CargarAsync(AppDbContext context)
	{
		var estados = await context.EstadosInscripcionActividad
			.AsNoTracking()
			.Where(e => e.Activo)
			.OrderBy(e => e.EstadoInscripcionActividadId)
			.ToListAsync();

		return new EstadosInscripcion
		{
			Confirmada = estados.FirstOrDefault(e =>
				e.CuentaCupo && !e.EsListaEspera && !e.EsEstadoFinal),
			ListaEspera = estados.FirstOrDefault(e => e.EsListaEspera && !e.EsEstadoFinal),
			Cancelada = estados.FirstOrDefault(e =>
					string.Equals(e.Codigo, CodigosEstado.InscripcionCancelada,
						StringComparison.OrdinalIgnoreCase))
				?? estados.FirstOrDefault(e =>
					e.EsEstadoFinal && !e.CuentaCupo && !e.EsListaEspera)
		};
	}
}
