using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoAnalisisyModelado.Infrastructure;
using ProyectoAnalisisyModelado.Models;
using ProyectoAnalisisyModelado.ViewModels;

namespace ProyectoAnalisisyModelado.Controllers
{
	public partial class ClienteController
	{
		// ============================================
		// SCRUM-30 - Actividades y clases grupales disponibles
		// ============================================
		[Authorize(Roles = "Cliente")]
		[HttpGet]
		public async Task<IActionResult> Actividades()
		{
			var clienteId = await ObtenerClienteActivoIdAsync();
			if (clienteId == null)
				return NotFound("No se encontró un perfil de cliente activo para esta cuenta.");

			var ahora = DateTime.Now;

			// Solo clases futuras, no finalizadas/canceladas y de actividades activas.
			var sesiones = await _context.SesionesActividad.AsNoTracking()
				.Where(s => s.FechaHoraInicio > ahora && s.Actividad.Activo && !s.Estado.EsEstadoFinal)
				.OrderBy(s => s.FechaHoraInicio)
				.Take(100)
				.Select(s => new
				{
					s.SesionActividadId,
					Actividad = s.Actividad.Nombre,
					s.Actividad.Descripcion,
					s.FechaHoraInicio,
					s.FechaHoraFin,
					Espacio = s.Espacio != null ? s.Espacio.Nombre : null,
					s.CupoMaximo
				})
				.ToListAsync();

			var ids = sesiones.Select(s => s.SesionActividadId).ToList();

			var ocupados = await _context.InscripcionesActividad.AsNoTracking()
				.Where(i => ids.Contains(i.SesionActividadId) && i.Estado.CuentaCupo)
				.GroupBy(i => i.SesionActividadId)
				.Select(g => new { SesionId = g.Key, Total = g.Count() })
				.ToDictionaryAsync(x => x.SesionId, x => x.Total);

			// Inscripciones activas (no finalizadas) del cliente en esas sesiones.
			var mias = await _context.InscripcionesActividad.AsNoTracking()
				.Where(i => i.ClienteId == clienteId && ids.Contains(i.SesionActividadId) && !i.Estado.EsEstadoFinal)
				.Select(i => new { i.SesionActividadId, i.Estado.EsListaEspera })
				.ToListAsync();
			var miInscripcionPorSesion = mias
				.GroupBy(m => m.SesionActividadId)
				.ToDictionary(g => g.Key, g => g.Any(x => x.EsListaEspera));

			var instructores = await (from sc in _context.SesionesActividadColaborador.AsNoTracking()
									  join p in _context.Personas.AsNoTracking() on sc.ColaboradorId equals p.PersonaId
									  where sc.EsResponsable && ids.Contains(sc.SesionActividadId)
									  select new { sc.SesionActividadId, p.Nombre, p.PrimerApellido })
									 .ToListAsync();
			var instructorPorSesion = instructores
				.GroupBy(x => x.SesionActividadId)
				.ToDictionary(g => g.Key, g => UnirApellidos(g.First().Nombre, g.First().PrimerApellido));

			var modelo = new ActividadesClienteViewModel
			{
				Sesiones = sesiones.Select(s =>
				{
					var tomados = ocupados.GetValueOrDefault(s.SesionActividadId, 0);
					var tieneInscripcion = miInscripcionPorSesion.TryGetValue(s.SesionActividadId, out var enEspera);
					return new SesionClienteViewModel
					{
						SesionActividadId = s.SesionActividadId,
						Actividad = s.Actividad,
						Descripcion = s.Descripcion,
						Inicio = s.FechaHoraInicio,
						Fin = s.FechaHoraFin,
						Espacio = s.Espacio ?? "Por confirmar",
						Instructor = instructorPorSesion.GetValueOrDefault(s.SesionActividadId, "Por confirmar"),
						CupoMaximo = s.CupoMaximo,
						CuposDisponibles = Math.Max(0, s.CupoMaximo - tomados),
						YaInscrito = tieneInscripcion,
						EnListaEspera = tieneInscripcion && enEspera
					};
				}).ToList()
			};

			// "Mis inscripciones": todas las activas del cliente en clases que todavía no empezaron.
			modelo.MisInscripciones = await _context.InscripcionesActividad.AsNoTracking()
				.Where(i => i.ClienteId == clienteId && !i.Estado.EsEstadoFinal &&
							i.Sesion.FechaHoraInicio > ahora)
				.OrderBy(i => i.Sesion.FechaHoraInicio)
				.Select(i => new MiInscripcionViewModel
				{
					InscripcionActividadId = i.InscripcionActividadId,
					Actividad = i.Sesion.Actividad.Nombre,
					Inicio = i.Sesion.FechaHoraInicio,
					Fin = i.Sesion.FechaHoraFin,
					Estado = i.Estado.Nombre,
					EsListaEspera = i.Estado.EsListaEspera
				})
				.ToListAsync();

			return View(modelo);
		}

		// ============================================
		// SCRUM-30 - Inscribirse (o entrar a la lista de espera si la clase está llena)
		// ============================================
		[Authorize(Roles = "Cliente")]
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Inscribirse(long sesionId)
		{
			var clienteId = await ObtenerClienteActivoIdAsync();
			if (clienteId == null)
				return NotFound("No se encontró un perfil de cliente activo para esta cuenta.");

			var estados = await EstadosInscripcion.CargarAsync(_context);
			if (estados.Confirmada == null)
				return VolverAActividades("ActividadError", "No se puede inscribir en este momento. Contacta con el administrador.");

			// Serializable: dos clientes que se inscriben a la vez no pueden pasarse del cupo.
			await using var transaccion = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

			var sesion = await _context.SesionesActividad.AsNoTracking()
				.Include(s => s.Actividad)
				.Include(s => s.Estado)
				.FirstOrDefaultAsync(s => s.SesionActividadId == sesionId);

			if (sesion == null || !sesion.Actividad.Activo || sesion.Estado.EsEstadoFinal)
				return VolverAActividades("ActividadError", "La clase seleccionada no está disponible.");
			if (sesion.FechaHoraInicio <= DateTime.Now)
				return VolverAActividades("ActividadError", "La clase ya comenzó y no admite inscripciones.");

			// Puede existir una fila previa del cliente en esta sesión (por ejemplo, una inscripción cancelada).
			var existente = await _context.InscripcionesActividad
				.FirstOrDefaultAsync(i => i.SesionActividadId == sesionId && i.ClienteId == clienteId);

			if (existente != null)
			{
				var estadoExistente = await _context.EstadosInscripcionActividad.AsNoTracking()
					.FirstAsync(e => e.EstadoInscripcionActividadId == existente.EstadoInscripcionActividadId);
				if (!estadoExistente.EsEstadoFinal)
					return VolverAActividades("ActividadError", "Ya estás inscripto/a en esta clase.");
			}

			var ocupados = await _context.InscripcionesActividad
				.CountAsync(i => i.SesionActividadId == sesionId && i.Estado.CuentaCupo);

			var llena = ocupados >= sesion.CupoMaximo;
			var destino = llena ? estados.ListaEspera : estados.Confirmada;
			if (destino == null)
				return VolverAActividades("ActividadError", "La clase está llena y no hay lista de espera disponible.");

			var ahora = DateTime.UtcNow;
			if (existente == null)
			{
				existente = new InscripcionActividad
				{
					SesionActividadId = sesionId,
					ClienteId = clienteId.Value,
					EstadoInscripcionActividadId = destino.EstadoInscripcionActividadId,
					FechaInscripcion = ahora
				};
				_context.InscripcionesActividad.Add(existente);
			}
			else
			{
				// Se reutiliza la fila cancelada para no duplicar (sesión, cliente).
				existente.EstadoInscripcionActividadId = destino.EstadoInscripcionActividadId;
				existente.FechaInscripcion = ahora;
				existente.FechaModificacion = ahora;
			}
			await _context.SaveChangesAsync();

			_context.HistorialesEstadoInscripcion.Add(new HistorialEstadoInscripcion
			{
				InscripcionActividadId = existente.InscripcionActividadId,
				EstadoInscripcionActividadId = destino.EstadoInscripcionActividadId,
				FechaCambio = ahora,
				UsuarioId = _userManager.GetUserId(User),
				Observacion = llena ? "Inscripción en lista de espera." : "Inscripción realizada por el cliente."
			});
			await _context.SaveChangesAsync();
			await transaccion.CommitAsync();

			return VolverAActividades("ActividadOk", llena
				? $"La clase \"{sesion.Actividad.Nombre}\" está llena: quedaste en la lista de espera."
				: $"¡Listo! Quedaste inscripto/a en \"{sesion.Actividad.Nombre}\".");
		}

		// ============================================
		// SCRUM-30 - Cancelar una inscripción propia
		// ============================================
		[Authorize(Roles = "Cliente")]
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> CancelarInscripcion(long inscripcionId)
		{
			var clienteId = await ObtenerClienteActivoIdAsync();
			if (clienteId == null)
				return NotFound("No se encontró un perfil de cliente activo para esta cuenta.");

			var estados = await EstadosInscripcion.CargarAsync(_context);
			if (estados.Cancelada == null)
				return VolverAActividades("ActividadError", "No se puede cancelar en este momento. Contacta con el administrador.");

			await using var transaccion = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

			// Se filtra por ClienteId: un cliente nunca puede cancelar la inscripción de otro.
			var inscripcion = await _context.InscripcionesActividad
				.FirstOrDefaultAsync(i => i.InscripcionActividadId == inscripcionId && i.ClienteId == clienteId);
			if (inscripcion == null)
				return NotFound();

			var estadoActual = await _context.EstadosInscripcionActividad.AsNoTracking()
				.FirstAsync(e => e.EstadoInscripcionActividadId == inscripcion.EstadoInscripcionActividadId);
			if (estadoActual.EsEstadoFinal)
				return VolverAActividades("ActividadError", "Esa inscripción ya no está activa.");

			var sesion = await _context.SesionesActividad.AsNoTracking()
				.FirstAsync(s => s.SesionActividadId == inscripcion.SesionActividadId);
			if (sesion.FechaHoraInicio <= DateTime.Now)
				return VolverAActividades("ActividadError", "No podés cancelar una clase que ya comenzó.");

			var ahora = DateTime.UtcNow;
			var usuarioId = _userManager.GetUserId(User);

			inscripcion.EstadoInscripcionActividadId = estados.Cancelada.EstadoInscripcionActividadId;
			inscripcion.FechaModificacion = ahora;
			_context.HistorialesEstadoInscripcion.Add(new HistorialEstadoInscripcion
			{
				InscripcionActividadId = inscripcion.InscripcionActividadId,
				EstadoInscripcionActividadId = estados.Cancelada.EstadoInscripcionActividadId,
				FechaCambio = ahora,
				UsuarioId = usuarioId,
				Observacion = "Inscripción cancelada por el cliente."
			});
			await _context.SaveChangesAsync();

			// Si liberó un cupo, el primero de la lista de espera pasa a confirmado.
			if (estadoActual.CuentaCupo && estados.Confirmada != null)
			{
				var ocupados = await _context.InscripcionesActividad
					.CountAsync(i => i.SesionActividadId == sesion.SesionActividadId && i.Estado.CuentaCupo);

				if (ocupados < sesion.CupoMaximo)
				{
					var siguiente = await _context.InscripcionesActividad
						.Where(i => i.SesionActividadId == sesion.SesionActividadId && i.Estado.EsListaEspera)
						.OrderBy(i => i.FechaInscripcion)
						.FirstOrDefaultAsync();

					if (siguiente != null)
					{
						siguiente.EstadoInscripcionActividadId = estados.Confirmada.EstadoInscripcionActividadId;
						siguiente.FechaModificacion = ahora;
						_context.HistorialesEstadoInscripcion.Add(new HistorialEstadoInscripcion
						{
							InscripcionActividadId = siguiente.InscripcionActividadId,
							EstadoInscripcionActividadId = estados.Confirmada.EstadoInscripcionActividadId,
							FechaCambio = ahora,
							UsuarioId = null,
							Observacion = "Promovido automáticamente desde la lista de espera."
						});
						await _context.SaveChangesAsync();
					}
				}
			}

			await transaccion.CommitAsync();
			return VolverAActividades("ActividadOk", "Tu inscripción se canceló correctamente.");
		}

		// ---------- Ayudas privadas ----------

		private IActionResult VolverAActividades(string clave, string mensaje)
		{
			TempData[clave] = mensaje;
			return RedirectToAction(nameof(Actividades));
		}

		// Devuelve el ClienteId (= PersonaId) solo si la cuenta tiene Persona y Cliente activos.
		private async Task<int?> ObtenerClienteActivoIdAsync()
		{
			var usuarioId = _userManager.GetUserId(User);
			if (string.IsNullOrEmpty(usuarioId)) return null;

			var persona = await _context.Personas.AsNoTracking()
				.FirstOrDefaultAsync(p => p.UsuarioId == usuarioId && p.Activo);
			if (persona == null) return null;

			var clienteActivo = await _context.Clientes
				.AnyAsync(c => c.IdCliente == persona.PersonaId && c.CuentaActiva);

			return clienteActivo ? persona.PersonaId : null;
		}
	}
}
