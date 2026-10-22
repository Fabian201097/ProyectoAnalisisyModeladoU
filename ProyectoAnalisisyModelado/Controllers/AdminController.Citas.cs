using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoAnalisisyModelado.Infrastructure;
using ProyectoAnalisisyModelado.Models;
using ProyectoAnalisisyModelado.ViewModels;

namespace ProyectoAnalisisyModelado.Controllers
{
	public partial class AdminController
	{
		// ============================================
		// SCRUM-26 - Listado global de citas con filtros
		// ============================================
		[HttpGet]
		public async Task<IActionResult> Citas(
			string? buscar, byte? estadoId, int? colaboradorId, DateTime? desde, DateTime? hasta)
		{
			const int limite = 200;

			var consulta = from c in _context.Citas.AsNoTracking()
						   join pc in _context.Personas.AsNoTracking() on c.ClienteId equals pc.PersonaId
						   join pk in _context.Personas.AsNoTracking() on c.ColaboradorId equals pk.PersonaId
						   select new { c, pc, pk };

			if (estadoId.HasValue)
				consulta = consulta.Where(x => x.c.EstadoCitaId == estadoId.Value);

			if (colaboradorId.HasValue)
				consulta = consulta.Where(x => x.c.ColaboradorId == colaboradorId.Value);

			if (desde.HasValue)
			{
				var fechaDesde = desde.Value.Date;
				consulta = consulta.Where(x => x.c.FechaHoraInicio >= fechaDesde);
			}

			if (hasta.HasValue)
			{
				var fechaHasta = hasta.Value.Date.AddDays(1);
				consulta = consulta.Where(x => x.c.FechaHoraInicio < fechaHasta);
			}

			buscar = buscar?.Trim();
			if (!string.IsNullOrWhiteSpace(buscar))
			{
				consulta = consulta.Where(x =>
					(x.pc.Nombre + " " + x.pc.PrimerApellido).Contains(buscar) ||
					x.c.Servicio.Nombre.Contains(buscar));
			}

			var filas = await consulta
				.OrderByDescending(x => x.c.FechaHoraInicio)
				.Take(limite + 1)
				.Select(x => new
				{
					x.c.CitaId,
					ClienteNombre = x.pc.Nombre,
					ClienteApellido1 = x.pc.PrimerApellido,
					ClienteApellido2 = x.pc.SegundoApellido,
					ColaboradorNombre = x.pk.Nombre,
					ColaboradorApellido1 = x.pk.PrimerApellido,
					Servicio = x.c.Servicio.Nombre,
					x.c.FechaHoraInicio,
					x.c.FechaHoraFin,
					Estado = x.c.Estado.Nombre,
					x.c.Estado.EsEstadoFinal
				})
				.ToListAsync();

			var modelo = new CitasAdminViewModel
			{
				Buscar = buscar,
				EstadoId = estadoId,
				ColaboradorId = colaboradorId,
				Desde = desde,
				Hasta = hasta,
				LimiteAlcanzado = filas.Count > limite,
				Citas = filas.Take(limite).Select(f => new CitaAdminItemViewModel
				{
					CitaId = f.CitaId,
					Cliente = UnirNombre(f.ClienteNombre, f.ClienteApellido1, f.ClienteApellido2),
					Colaborador = UnirNombre(f.ColaboradorNombre, f.ColaboradorApellido1),
					Servicio = f.Servicio,
					Inicio = f.FechaHoraInicio,
					Fin = f.FechaHoraFin,
					Estado = f.Estado,
					EsEstadoFinal = f.EsEstadoFinal
				}).ToList(),
				Estados = await ListarEstadosCitaAsync(),
				Colaboradores = await ListarColaboradoresAsync()
			};

			return View(modelo);
		}

		private async Task<List<SelectListItem>> ListarEstadosCitaAsync() =>
			await _context.EstadosCita.AsNoTracking()
				.Where(e => e.Activo)
				.OrderBy(e => e.EstadoCitaId)
				.Select(e => new SelectListItem(e.Nombre, e.EstadoCitaId.ToString()))
				.ToListAsync();

		// ============================================
		// SCRUM-26 - Detalle de una cita + historial
		// ============================================
		[HttpGet]
		public async Task<IActionResult> DetalleCita(long id)
		{
			var cita = await _context.Citas.AsNoTracking()
				.Include(c => c.Estado)
				.Include(c => c.Servicio)
				.FirstOrDefaultAsync(c => c.CitaId == id);
			if (cita == null) return NotFound();

			var nombres = await ObtenerNombresAsync(cita.ClienteId, cita.ColaboradorId);

			var historial = await (from h in _context.HistorialesEstadoCita.AsNoTracking()
								   join e in _context.EstadosCita on h.EstadoCitaId equals e.EstadoCitaId
								   where h.CitaId == id
								   orderby h.FechaCambio descending
								   select new { h.FechaCambio, Estado = e.Nombre, h.UsuarioId, h.Observacion })
								  .ToListAsync();

			// Correo de quien hizo cada cambio (Identity vive en otro contexto).
			var usuarioIds = historial.Where(h => h.UsuarioId != null).Select(h => h.UsuarioId!).Distinct().ToList();
			var correos = await _identityContext.Users.AsNoTracking()
				.Where(u => usuarioIds.Contains(u.Id))
				.ToDictionaryAsync(u => u.Id, u => u.Email ?? u.UserName ?? "");

			var modelo = new CitaDetalleAdminViewModel
			{
				CitaId = cita.CitaId,
				Cliente = nombres.GetValueOrDefault(cita.ClienteId, "Cliente sin datos"),
				Colaborador = nombres.GetValueOrDefault(cita.ColaboradorId, "Colaborador sin datos"),
				Servicio = cita.Servicio.Nombre,
				Inicio = cita.FechaHoraInicio,
				Fin = cita.FechaHoraFin,
				Estado = cita.Estado.Nombre,
				EsEstadoFinal = cita.Estado.EsEstadoFinal,
				ObservacionCliente = cita.ObservacionCliente,
				MotivoCancelacion = cita.MotivoCancelacion,
				Historial = historial.Select(h => new CitaHistorialItemViewModel
				{
					Fecha = h.FechaCambio,
					Estado = h.Estado,
					Usuario = h.UsuarioId != null ? correos.GetValueOrDefault(h.UsuarioId) : null,
					Observacion = h.Observacion
				}).ToList(),
				// Solo se ofrecen los estados distintos al actual.
				EstadosDisponibles = (await ListarEstadosCitaAsync())
					.Where(e => e.Value != cita.EstadoCitaId.ToString()).ToList()
			};

			return View(modelo);
		}

		// ============================================
		// SCRUM-26 - Cambiar estado / cancelar una cita
		// ============================================
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> CambiarEstadoCita(long citaId, byte nuevoEstadoId, string? motivo)
		{
			// Sin Include: el estado actual se consulta aparte para no dejar navegaciones desactualizadas.
			var cita = await _context.Citas.FirstOrDefaultAsync(c => c.CitaId == citaId);
			if (cita == null) return NotFound();

			var estadoActual = await _context.EstadosCita.AsNoTracking()
				.FirstAsync(e => e.EstadoCitaId == cita.EstadoCitaId);
			if (estadoActual.EsEstadoFinal)
				return ErrorCita(citaId, "La cita ya está en un estado final y no se puede modificar.");

			var nuevo = await _context.EstadosCita.AsNoTracking()
				.FirstOrDefaultAsync(e => e.EstadoCitaId == nuevoEstadoId && e.Activo);
			if (nuevo == null)
				return ErrorCita(citaId, "El estado seleccionado no es válido.");
			if (nuevo.EstadoCitaId == cita.EstadoCitaId)
				return ErrorCita(citaId, "La cita ya tiene ese estado.");

			motivo = motivo?.Trim();
			var esCancelacion = string.Equals(nuevo.Codigo, CodigosEstado.CitaCancelada,
				StringComparison.OrdinalIgnoreCase);

			if (esCancelacion && string.IsNullOrWhiteSpace(motivo))
				return ErrorCita(citaId, "Indicá el motivo de la cancelación.");
			if (motivo != null && motivo.Length > 500)
				return ErrorCita(citaId, "El motivo no puede superar 500 caracteres.");

			cita.EstadoCitaId = nuevo.EstadoCitaId;
			cita.FechaModificacion = DateTime.UtcNow;
			if (esCancelacion)
				cita.MotivoCancelacion = motivo;

			_context.HistorialesEstadoCita.Add(new HistorialEstadoCita
			{
				CitaId = cita.CitaId,
				EstadoCitaId = nuevo.EstadoCitaId,
				FechaCambio = DateTime.UtcNow,
				UsuarioId = _userManager.GetUserId(User),
				Observacion = string.IsNullOrWhiteSpace(motivo) ? "Cambio de estado por administración." : motivo
			});

			await _context.SaveChangesAsync();
			TempData["CitaOk"] = $"La cita #{cita.CitaId} ahora está en estado \"{nuevo.Nombre}\".";
			return RedirectToAction(nameof(DetalleCita), new { id = citaId });
		}

		private IActionResult ErrorCita(long citaId, string mensaje)
		{
			TempData["CitaError"] = mensaje;
			return RedirectToAction(nameof(DetalleCita), new { id = citaId });
		}

		// ============================================
		// SCRUM-26 - Reasignar una cita a otro colaborador
		// ============================================
		[HttpGet]
		public async Task<IActionResult> ReasignarCita(long id)
		{
			var cita = await _context.Citas.AsNoTracking().FirstOrDefaultAsync(c => c.CitaId == id);
			if (cita == null) return NotFound();

			var motivoBloqueo = await MotivoNoReasignableAsync(cita);
			if (motivoBloqueo != null) return ErrorCita(id, motivoBloqueo);

			var modelo = new ReasignarCitaViewModel { CitaId = cita.CitaId };
			await CompletarReasignacionAsync(modelo, cita);
			return View(modelo);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> ReasignarCita(
			long citaId, int? nuevoColaboradorId, string? observacion)
		{
			var cita = await _context.Citas.FirstOrDefaultAsync(c => c.CitaId == citaId);
			if (cita == null) return NotFound();

			var motivoBloqueo = await MotivoNoReasignableAsync(cita);
			if (motivoBloqueo != null) return ErrorCita(cita.CitaId, motivoBloqueo);

			// Solo se reciben estos tres datos; el resto del modelo se vuelve a leer de la BD.
			var modelo = new ReasignarCitaViewModel
			{
				CitaId = citaId,
				NuevoColaboradorId = nuevoColaboradorId,
				Observacion = observacion?.Trim()
			};

			if (!modelo.NuevoColaboradorId.HasValue)
				ModelState.AddModelError(nameof(modelo.NuevoColaboradorId), "Seleccioná el nuevo colaborador.");
			if (modelo.Observacion != null && modelo.Observacion.Length > 300)
				ModelState.AddModelError(nameof(modelo.Observacion), "El motivo no puede superar 300 caracteres.");

			string? nombreNuevo = null;
			if (ModelState.IsValid)
			{
				var nuevoId = modelo.NuevoColaboradorId!.Value;
				var nombres = await ObtenerNombresAsync(cita.ColaboradorId, nuevoId);
				nombreNuevo = nombres.GetValueOrDefault(nuevoId, "el colaborador");

				if (nuevoId == cita.ColaboradorId)
				{
					ModelState.AddModelError(nameof(modelo.NuevoColaboradorId),
						"La cita ya está asignada a ese colaborador.");
				}
				else
				{
					// El colaborador debe estar activo y atender este servicio.
					var elegibles = await ListarColaboradoresAsync(cita.ServicioId, cita.ColaboradorId);
					if (!elegibles.Any(x => x.Value == nuevoId.ToString()))
					{
						ModelState.AddModelError(nameof(modelo.NuevoColaboradorId),
							"El colaborador no está activo o no atiende este servicio.");
					}
					else
					{
						var problema = await ValidarDisponibilidadColaboradorAsync(
							nuevoId, cita.FechaHoraInicio, cita.FechaHoraFin, ignorarCitaId: cita.CitaId);
						if (problema != null)
						{
							ModelState.AddModelError(nameof(modelo.NuevoColaboradorId),
								$"{nombreNuevo} {problema}");
						}
					}
				}
			}

			if (!ModelState.IsValid)
			{
				await CompletarReasignacionAsync(modelo, cita);
				return View(modelo);
			}

			var anteriorId = cita.ColaboradorId;
			var nombresFinal = await ObtenerNombresAsync(anteriorId);
			var detalleHistorial = $"Reasignada de {nombresFinal.GetValueOrDefault(anteriorId, "colaborador anterior")} " +
							  $"a {nombreNuevo}." +
							  (string.IsNullOrWhiteSpace(modelo.Observacion) ? "" : $" Motivo: {modelo.Observacion.Trim()}");

			cita.ColaboradorId = modelo.NuevoColaboradorId!.Value;
			cita.FechaModificacion = DateTime.UtcNow;

			// La reasignación no cambia el estado, pero queda registrada en el historial.
			_context.HistorialesEstadoCita.Add(new HistorialEstadoCita
			{
				CitaId = cita.CitaId,
				EstadoCitaId = cita.EstadoCitaId,
				FechaCambio = DateTime.UtcNow,
				UsuarioId = _userManager.GetUserId(User),
				Observacion = Recortar(detalleHistorial, 500)
			});

			await _context.SaveChangesAsync();
			TempData["CitaOk"] = $"La cita #{cita.CitaId} se reasignó a {nombreNuevo}.";
			return RedirectToAction(nameof(DetalleCita), new { id = cita.CitaId });
		}

		// Una cita solo se reasigna si sigue activa y todavía no empezó.
		private async Task<string?> MotivoNoReasignableAsync(Cita cita)
		{
			var estado = await _context.EstadosCita.AsNoTracking()
				.FirstAsync(e => e.EstadoCitaId == cita.EstadoCitaId);
			if (estado.EsEstadoFinal)
				return "No se puede reasignar una cita en estado final.";
			if (cita.FechaHoraInicio <= DateTime.Now)
				return "No se puede reasignar una cita que ya comenzó.";
			return null;
		}

		private async Task CompletarReasignacionAsync(ReasignarCitaViewModel modelo, Cita cita)
		{
			var servicio = await _context.Servicios.AsNoTracking()
				.FirstAsync(s => s.ServicioId == cita.ServicioId);
			var nombres = await ObtenerNombresAsync(cita.ClienteId, cita.ColaboradorId);

			modelo.Cliente = nombres.GetValueOrDefault(cita.ClienteId, "Cliente sin datos");
			modelo.ColaboradorActual = nombres.GetValueOrDefault(cita.ColaboradorId, "Colaborador sin datos");
			modelo.Servicio = servicio.Nombre;
			modelo.Inicio = cita.FechaHoraInicio;
			modelo.Fin = cita.FechaHoraFin;
			modelo.Colaboradores = await ListarColaboradoresAsync(cita.ServicioId, cita.ColaboradorId);
		}
	}
}
