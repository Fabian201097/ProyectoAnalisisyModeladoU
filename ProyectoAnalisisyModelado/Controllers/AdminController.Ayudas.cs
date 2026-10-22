using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoAnalisisyModelado.Infrastructure;

namespace ProyectoAnalisisyModelado.Controllers
{
	// Métodos compartidos por Citas (SCRUM-26), Horarios (SCRUM-27) y Actividades (SCRUM-29).
	public partial class AdminController
	{
		private static string UnirNombre(params string?[] partes) =>
			string.Join(" ", partes.Where(x => !string.IsNullOrWhiteSpace(x)));

		private static string? Recortar(string? texto, int maximo) =>
			texto != null && texto.Length > maximo ? texto[..maximo] : texto;

		// Colaboradores activos (Colaborador + Persona). Si se indica un servicio,
		// solo los que lo tienen asignado y activo.
		private async Task<List<SelectListItem>> ListarColaboradoresAsync(
			int? servicioId = null, int? excluirId = null)
		{
			var consulta = from col in _context.Colaboradores.AsNoTracking()
						   join p in _context.Personas.AsNoTracking()
							   on col.ColaboradorId equals p.PersonaId
						   where col.Activo && p.Activo
						   select new { col.ColaboradorId, p.Nombre, p.PrimerApellido, p.SegundoApellido };

			if (servicioId.HasValue)
			{
				var servicio = servicioId.Value;
				consulta = consulta.Where(x => _context.ColaboradoresServicio.Any(cs =>
					cs.ColaboradorId == x.ColaboradorId && cs.ServicioId == servicio && cs.Activo));
			}

			if (excluirId.HasValue)
			{
				var excluir = excluirId.Value;
				consulta = consulta.Where(x => x.ColaboradorId != excluir);
			}

			var filas = await consulta.OrderBy(x => x.Nombre).ThenBy(x => x.PrimerApellido).ToListAsync();
			return filas
				.Select(x => new SelectListItem(
					UnirNombre(x.Nombre, x.PrimerApellido, x.SegundoApellido),
					x.ColaboradorId.ToString()))
				.ToList();
		}

		// Nombre de una persona (cliente o colaborador) a partir de su PersonaId.
		private async Task<Dictionary<int, string>> ObtenerNombresAsync(params int[] personaIds)
		{
			var ids = personaIds.Distinct().ToList();
			var personas = await _context.Personas.AsNoTracking()
				.Where(p => ids.Contains(p.PersonaId))
				.Select(p => new { p.PersonaId, p.Nombre, p.PrimerApellido, p.SegundoApellido })
				.ToListAsync();

			return personas.ToDictionary(
				p => p.PersonaId,
				p => UnirNombre(p.Nombre, p.PrimerApellido, p.SegundoApellido));
		}

		// Devuelve null si el colaborador puede atender en ese intervalo;
		// si no, el motivo para mostrárselo al administrador.
		// Revisa: horario semanal, bloqueos, otras citas y otras sesiones grupales.
		private async Task<string?> ValidarDisponibilidadColaboradorAsync(
			int colaboradorId, DateTime inicio, DateTime fin,
			long? ignorarCitaId = null, long? ignorarSesionId = null)
		{
			if (fin.Date != inicio.Date)
				return "El horario no puede cruzar la medianoche.";

			var dia = DiasSemana.DesdeFecha(inicio);
			var fecha = inicio.Date;
			var horaInicio = inicio.TimeOfDay;
			var horaFin = fin.TimeOfDay;

			var dentroDeHorario = await _context.HorariosColaborador.AsNoTracking().AnyAsync(h =>
				h.ColaboradorId == colaboradorId && h.Activo && h.DiaSemana == dia &&
				h.HoraInicio <= horaInicio && h.HoraFin >= horaFin &&
				(h.VigenteDesde == null || h.VigenteDesde <= fecha) &&
				(h.VigenteHasta == null || h.VigenteHasta >= fecha));

			if (!dentroDeHorario)
				return "no tiene un horario configurado que cubra ese día y esa hora.";

			var bloqueado = await _context.BloqueosHorario.AsNoTracking().AnyAsync(b =>
				b.ColaboradorId == colaboradorId && b.Activo &&
				b.FechaInicio < fin && b.FechaFin > inicio);

			if (bloqueado)
				return "tiene un bloqueo de horario en ese período.";

			var citaId = ignorarCitaId ?? 0;
			var citaChoca = await _context.Citas.AsNoTracking().AnyAsync(c =>
				c.ColaboradorId == colaboradorId && c.CitaId != citaId &&
				!c.Estado.EsEstadoFinal &&
				c.FechaHoraInicio < fin && c.FechaHoraFin > inicio);

			if (citaChoca)
				return "ya tiene otra cita en ese horario.";

			var sesionId = ignorarSesionId ?? 0;
			var sesionChoca = await _context.SesionesActividadColaborador.AsNoTracking().AnyAsync(sc =>
				sc.ColaboradorId == colaboradorId && sc.SesionActividadId != sesionId &&
				!sc.Sesion.Estado.EsEstadoFinal &&
				sc.Sesion.FechaHoraInicio < fin && sc.Sesion.FechaHoraFin > inicio);

			if (sesionChoca)
				return "ya está asignado a otra clase grupal en ese horario.";

			return null;
		}
	}
}
