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
		// SCRUM-29 - Catálogo de actividades
		// ============================================
		[HttpGet]
		public async Task<IActionResult> Actividades()
		{
			var ahora = DateTime.Now;
			var actividades = await _context.Actividades.AsNoTracking()
				.OrderByDescending(a => a.Activo).ThenBy(a => a.Nombre)
				.Select(a => new ActividadListadoViewModel
				{
					ActividadId = a.ActividadId,
					Nombre = a.Nombre,
					Descripcion = a.Descripcion,
					DuracionMinutos = a.DuracionMinutos,
					Activo = a.Activo,
					SesionesProgramadas = _context.SesionesActividad.Count(s =>
						s.ActividadId == a.ActividadId &&
						s.FechaHoraInicio > ahora && !s.Estado.EsEstadoFinal)
				})
				.ToListAsync();

			return View(actividades);
		}

		[HttpGet]
		public IActionResult CrearActividad() => View("ActividadForm", new ActividadFormViewModel());

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> CrearActividad(ActividadFormViewModel modelo)
		{
			await ValidarActividadAsync(modelo);
			if (!ModelState.IsValid) return View("ActividadForm", modelo);

			_context.Actividades.Add(new Actividad
			{
				Nombre = modelo.Nombre.Trim(),
				Descripcion = string.IsNullOrWhiteSpace(modelo.Descripcion) ? null : modelo.Descripcion.Trim(),
				DuracionMinutos = modelo.DuracionMinutos,
				Activo = modelo.Activo,
				FechaCreacion = DateTime.UtcNow
			});
			await _context.SaveChangesAsync();

			TempData["ActividadesOk"] = $"La actividad \"{modelo.Nombre.Trim()}\" se creó correctamente.";
			return RedirectToAction(nameof(Actividades));
		}

		[HttpGet]
		public async Task<IActionResult> EditarActividad(int id)
		{
			var actividad = await _context.Actividades.AsNoTracking().FirstOrDefaultAsync(a => a.ActividadId == id);
			if (actividad == null) return NotFound();

			return View("ActividadForm", new ActividadFormViewModel
			{
				ActividadId = actividad.ActividadId,
				Nombre = actividad.Nombre,
				Descripcion = actividad.Descripcion,
				DuracionMinutos = actividad.DuracionMinutos,
				Activo = actividad.Activo
			});
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> EditarActividad(ActividadFormViewModel modelo)
		{
			var actividad = await _context.Actividades.FirstOrDefaultAsync(a => a.ActividadId == modelo.ActividadId);
			if (actividad == null) return NotFound();

			await ValidarActividadAsync(modelo);
			if (!ModelState.IsValid) return View("ActividadForm", modelo);

			actividad.Nombre = modelo.Nombre.Trim();
			actividad.Descripcion = string.IsNullOrWhiteSpace(modelo.Descripcion) ? null : modelo.Descripcion.Trim();
			actividad.DuracionMinutos = modelo.DuracionMinutos;
			actividad.Activo = modelo.Activo;
			actividad.FechaModificacion = DateTime.UtcNow;
			await _context.SaveChangesAsync();

			TempData["ActividadesOk"] = $"La actividad \"{actividad.Nombre}\" se actualizó correctamente.";
			return RedirectToAction(nameof(Actividades));
		}

		// Una actividad inactiva deja de aparecer para los clientes, pero conserva sus sesiones.
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> CambiarEstadoActividad(int id)
		{
			var actividad = await _context.Actividades.FirstOrDefaultAsync(a => a.ActividadId == id);
			if (actividad == null) return NotFound();

			actividad.Activo = !actividad.Activo;
			actividad.FechaModificacion = DateTime.UtcNow;
			await _context.SaveChangesAsync();

			TempData["ActividadesOk"] = $"La actividad \"{actividad.Nombre}\" ahora está {(actividad.Activo ? "activa" : "inactiva")}.";
			return RedirectToAction(nameof(Actividades));
		}

		private async Task ValidarActividadAsync(ActividadFormViewModel modelo)
		{
			var nombre = modelo.Nombre?.Trim();
			if (string.IsNullOrWhiteSpace(nombre)) return;

			var repetida = await _context.Actividades.AsNoTracking()
				.AnyAsync(a => a.Nombre == nombre && a.ActividadId != modelo.ActividadId);
			if (repetida)
				ModelState.AddModelError(nameof(modelo.Nombre), "Ya existe una actividad con ese nombre.");
		}

		// ============================================
		// SCRUM-29 - Sesiones (clases) de una actividad
		// ============================================
		[HttpGet]
		public async Task<IActionResult> SesionesActividad(int id, bool incluirPasadas = false)
		{
			var actividad = await _context.Actividades.AsNoTracking().FirstOrDefaultAsync(a => a.ActividadId == id);
			if (actividad == null) return NotFound();

			var consulta = _context.SesionesActividad.AsNoTracking().Where(s => s.ActividadId == id);
			if (!incluirPasadas)
			{
				var ahora = DateTime.Now;
				consulta = consulta.Where(s => s.FechaHoraFin >= ahora);
			}

			var sesiones = await consulta
				.OrderBy(s => s.FechaHoraInicio)
				.Select(s => new
				{
					s.SesionActividadId,
					s.FechaHoraInicio,
					s.FechaHoraFin,
					Espacio = s.Espacio != null ? s.Espacio.Nombre : null,
					s.CupoMaximo,
					Estado = s.Estado.Nombre,
					s.Estado.EsEstadoFinal
				})
				.ToListAsync();

			var ids = sesiones.Select(s => s.SesionActividadId).ToList();

			// Cupos ocupados y lista de espera, según las banderas del estado de cada inscripción.
			var conteos = await _context.InscripcionesActividad.AsNoTracking()
				.Where(i => ids.Contains(i.SesionActividadId))
				.GroupBy(i => i.SesionActividadId)
				.Select(g => new
				{
					SesionId = g.Key,
					Ocupados = g.Count(i => i.Estado.CuentaCupo),
					Espera = g.Count(i => i.Estado.EsListaEspera)
				})
				.ToListAsync();
			var conteoPorSesion = conteos.ToDictionary(c => c.SesionId);

			var responsables = await (from sc in _context.SesionesActividadColaborador.AsNoTracking()
									  join p in _context.Personas.AsNoTracking() on sc.ColaboradorId equals p.PersonaId
									  where sc.EsResponsable && ids.Contains(sc.SesionActividadId)
									  select new { sc.SesionActividadId, p.Nombre, p.PrimerApellido })
									 .ToListAsync();
			var responsablePorSesion = responsables
				.GroupBy(r => r.SesionActividadId)
				.ToDictionary(g => g.Key, g => UnirNombre(g.First().Nombre, g.First().PrimerApellido));

			var modelo = new SesionesActividadViewModel
			{
				ActividadId = actividad.ActividadId,
				ActividadNombre = actividad.Nombre,
				IncluirPasadas = incluirPasadas,
				Sesiones = sesiones.Select(s =>
				{
					conteoPorSesion.TryGetValue(s.SesionActividadId, out var conteo);
					return new SesionListadoViewModel
					{
						SesionActividadId = s.SesionActividadId,
						Inicio = s.FechaHoraInicio,
						Fin = s.FechaHoraFin,
						Espacio = s.Espacio ?? "Sin espacio asignado",
						Responsable = responsablePorSesion.GetValueOrDefault(s.SesionActividadId, "Sin responsable"),
						CupoMaximo = s.CupoMaximo,
						CuposOcupados = conteo?.Ocupados ?? 0,
						EnEspera = conteo?.Espera ?? 0,
						Estado = s.Estado,
						EsEstadoFinal = s.EsEstadoFinal
					};
				}).ToList()
			};

			return View(modelo);
		}

		[HttpGet]
		public async Task<IActionResult> CrearSesion(int actividadId)
		{
			var actividad = await _context.Actividades.AsNoTracking()
				.FirstOrDefaultAsync(a => a.ActividadId == actividadId);
			if (actividad == null) return NotFound();

			if (!actividad.Activo)
			{
				TempData["ActividadesError"] = "La actividad está inactiva: activala antes de programar clases.";
				return RedirectToAction(nameof(Actividades));
			}

			var modelo = new SesionFormViewModel { ActividadId = actividadId };
			await CargarListasSesionAsync(modelo);
			return View("SesionForm", modelo);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> CrearSesion(SesionFormViewModel modelo)
		{
			var actividad = await _context.Actividades.AsNoTracking()
				.FirstOrDefaultAsync(a => a.ActividadId == modelo.ActividadId);
			if (actividad == null) return NotFound();

			if (!actividad.Activo)
			{
				TempData["ActividadesError"] = "La actividad está inactiva: activala antes de programar clases.";
				return RedirectToAction(nameof(Actividades));
			}

			await ValidarSesionAsync(modelo, null);

			var estadoInicial = await ObtenerEstadoSesionInicialAsync();
			if (estadoInicial == null)
				ModelState.AddModelError(string.Empty, "No hay un estado inicial configurado para las sesiones.");

			if (!ModelState.IsValid)
			{
				await CargarListasSesionAsync(modelo);
				return View("SesionForm", modelo);
			}

			var sesion = new SesionActividad
			{
				ActividadId = modelo.ActividadId,
				EstadoSesionActividadId = estadoInicial!.EstadoSesionActividadId,
				EspacioId = modelo.EspacioId,
				FechaHoraInicio = modelo.FechaHoraInicio!.Value,
				FechaHoraFin = modelo.FechaHoraFin!.Value,
				CupoMaximo = modelo.CupoMaximo!.Value,
				Observacion = string.IsNullOrWhiteSpace(modelo.Observacion) ? null : modelo.Observacion.Trim(),
				FechaCreacion = DateTime.UtcNow
			};

			foreach (var (colaboradorId, esResponsable) in ColaboradoresDeseados(modelo))
			{
				sesion.Colaboradores.Add(new SesionActividadColaborador
				{
					ColaboradorId = colaboradorId,
					EsResponsable = esResponsable
				});
			}

			_context.SesionesActividad.Add(sesion);
			await _context.SaveChangesAsync();

			TempData["ActividadesOk"] = $"La clase de \"{actividad.Nombre}\" se programó correctamente.";
			return RedirectToAction(nameof(SesionesActividad), new { id = modelo.ActividadId });
		}

		[HttpGet]
		public async Task<IActionResult> EditarSesion(long id)
		{
			var sesion = await _context.SesionesActividad.AsNoTracking()
				.Include(s => s.Colaboradores)
				.FirstOrDefaultAsync(s => s.SesionActividadId == id);
			if (sesion == null) return NotFound();

			var bloqueo = await MotivoNoEditableSesionAsync(sesion);
			if (bloqueo != null)
			{
				TempData["ActividadesError"] = bloqueo;
				return RedirectToAction(nameof(SesionesActividad), new { id = sesion.ActividadId });
			}

			var modelo = new SesionFormViewModel
			{
				SesionActividadId = sesion.SesionActividadId,
				ActividadId = sesion.ActividadId,
				FechaHoraInicio = sesion.FechaHoraInicio,
				FechaHoraFin = sesion.FechaHoraFin,
				EspacioId = sesion.EspacioId,
				CupoMaximo = sesion.CupoMaximo,
				Observacion = sesion.Observacion,
				ResponsableId = sesion.Colaboradores.FirstOrDefault(c => c.EsResponsable)?.ColaboradorId,
				ApoyoIds = sesion.Colaboradores.Where(c => !c.EsResponsable).Select(c => c.ColaboradorId).ToList()
			};
			await CargarListasSesionAsync(modelo);
			return View("SesionForm", modelo);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> EditarSesion(SesionFormViewModel modelo)
		{
			var sesion = await _context.SesionesActividad
				.Include(s => s.Colaboradores)
				.FirstOrDefaultAsync(s => s.SesionActividadId == modelo.SesionActividadId);
			if (sesion == null) return NotFound();

			var bloqueo = await MotivoNoEditableSesionAsync(sesion);
			if (bloqueo != null)
			{
				TempData["ActividadesError"] = bloqueo;
				return RedirectToAction(nameof(SesionesActividad), new { id = sesion.ActividadId });
			}

			// La actividad de una sesión no se cambia desde el formulario.
			modelo.ActividadId = sesion.ActividadId;
			await ValidarSesionAsync(modelo, sesion.SesionActividadId);

			if (!ModelState.IsValid)
			{
				await CargarListasSesionAsync(modelo);
				return View("SesionForm", modelo);
			}

			sesion.EspacioId = modelo.EspacioId;
			sesion.FechaHoraInicio = modelo.FechaHoraInicio!.Value;
			sesion.FechaHoraFin = modelo.FechaHoraFin!.Value;
			sesion.CupoMaximo = modelo.CupoMaximo!.Value;
			sesion.Observacion = string.IsNullOrWhiteSpace(modelo.Observacion) ? null : modelo.Observacion.Trim();
			sesion.FechaModificacion = DateTime.UtcNow;

			// Sincroniza los instructores: quita los que ya no están, actualiza el rol y agrega los nuevos.
			var deseados = ColaboradoresDeseados(modelo).ToDictionary(x => x.ColaboradorId, x => x.EsResponsable);
			foreach (var actual in sesion.Colaboradores.ToList())
			{
				if (deseados.TryGetValue(actual.ColaboradorId, out var esResponsable))
					actual.EsResponsable = esResponsable;
				else
					_context.SesionesActividadColaborador.Remove(actual);
			}
			foreach (var (colaboradorId, esResponsable) in deseados)
			{
				if (!sesion.Colaboradores.Any(c => c.ColaboradorId == colaboradorId))
				{
					sesion.Colaboradores.Add(new SesionActividadColaborador
					{
						ColaboradorId = colaboradorId,
						EsResponsable = esResponsable
					});
				}
			}

			await _context.SaveChangesAsync();

			TempData["ActividadesOk"] = "La clase se actualizó correctamente.";
			return RedirectToAction(nameof(SesionesActividad), new { id = sesion.ActividadId });
		}

		// ============================================
		// SCRUM-29 - Cancelar una clase (cancela también las inscripciones activas)
		// ============================================
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> CancelarSesion(long id)
		{
			var sesion = await _context.SesionesActividad.FirstOrDefaultAsync(s => s.SesionActividadId == id);
			if (sesion == null) return NotFound();

			IActionResult Volver(string clave, string mensaje)
			{
				TempData[clave] = mensaje;
				return RedirectToAction(nameof(SesionesActividad), new { id = sesion.ActividadId });
			}

			var estadoActual = await _context.EstadosSesionActividad.AsNoTracking()
				.FirstAsync(e => e.EstadoSesionActividadId == sesion.EstadoSesionActividadId);
			if (estadoActual.EsEstadoFinal)
				return Volver("ActividadesError", "La clase ya está en un estado final y no se puede cancelar.");

			var cancelada = await _context.EstadosSesionActividad.AsNoTracking()
				.FirstOrDefaultAsync(e => e.Codigo == CodigosEstado.SesionCancelada && e.Activo);
			if (cancelada == null)
				return Volver("ActividadesError", "No existe el estado de sesión cancelada en la base de datos.");

			var estadosInscripcion = await EstadosInscripcion.CargarAsync(_context);
			var activas = await _context.InscripcionesActividad
				.Where(i => i.SesionActividadId == id && !i.Estado.EsEstadoFinal)
				.ToListAsync();

			if (activas.Count > 0 && estadosInscripcion.Cancelada == null)
				return Volver("ActividadesError", "No existe el estado de inscripción cancelada en la base de datos.");

			var ahora = DateTime.UtcNow;
			var usuarioId = _userManager.GetUserId(User);

			sesion.EstadoSesionActividadId = cancelada.EstadoSesionActividadId;
			sesion.FechaModificacion = ahora;

			foreach (var inscripcion in activas)
			{
				inscripcion.EstadoInscripcionActividadId = estadosInscripcion.Cancelada!.EstadoInscripcionActividadId;
				inscripcion.FechaModificacion = ahora;
				_context.HistorialesEstadoInscripcion.Add(new HistorialEstadoInscripcion
				{
					InscripcionActividadId = inscripcion.InscripcionActividadId,
					EstadoInscripcionActividadId = estadosInscripcion.Cancelada.EstadoInscripcionActividadId,
					FechaCambio = ahora,
					UsuarioId = usuarioId,
					Observacion = "Clase cancelada por administración."
				});
			}

			// Un solo SaveChanges: la clase y todas sus inscripciones se cancelan juntas o no se cancela nada.
			await _context.SaveChangesAsync();

			return Volver("ActividadesOk",
				activas.Count == 0
					? "La clase se canceló."
					: $"La clase se canceló y se cancelaron {activas.Count} inscripción(es).");
		}

		// ============================================
		// SCRUM-29 - Inscritos de una clase
		// ============================================
		[HttpGet]
		public async Task<IActionResult> InscritosSesion(long id)
		{
			var sesion = await _context.SesionesActividad.AsNoTracking()
				.Include(s => s.Actividad)
				.FirstOrDefaultAsync(s => s.SesionActividadId == id);
			if (sesion == null) return NotFound();

			var filas = await (from i in _context.InscripcionesActividad.AsNoTracking()
							   join p in _context.Personas.AsNoTracking() on i.ClienteId equals p.PersonaId
							   where i.SesionActividadId == id
							   orderby i.FechaInscripcion
							   select new
							   {
								   p.Nombre,
								   p.PrimerApellido,
								   p.SegundoApellido,
								   Estado = i.Estado.Nombre,
								   i.Estado.CuentaCupo,
								   i.Estado.EsListaEspera,
								   i.FechaInscripcion
							   }).ToListAsync();

			return View(new InscritosSesionViewModel
			{
				SesionActividadId = sesion.SesionActividadId,
				ActividadId = sesion.ActividadId,
				Actividad = sesion.Actividad.Nombre,
				Inicio = sesion.FechaHoraInicio,
				Fin = sesion.FechaHoraFin,
				CupoMaximo = sesion.CupoMaximo,
				Inscritos = filas.Select(f => new InscritoSesionViewModel
				{
					Cliente = UnirNombre(f.Nombre, f.PrimerApellido, f.SegundoApellido),
					Estado = f.Estado,
					CuentaCupo = f.CuentaCupo,
					EsListaEspera = f.EsListaEspera,
					FechaInscripcion = f.FechaInscripcion
				}).ToList()
			});
		}

		// ---------- Ayudas privadas de sesiones ----------

		private async Task<EstadoSesionActividad?> ObtenerEstadoSesionInicialAsync()
		{
			var estados = await _context.EstadosSesionActividad.AsNoTracking()
				.Where(e => e.Activo)
				.OrderBy(e => e.EstadoSesionActividadId)
				.ToListAsync();

			return estados.FirstOrDefault(e =>
					   string.Equals(e.Codigo, CodigosEstado.SesionProgramada, StringComparison.OrdinalIgnoreCase))
				   ?? estados.FirstOrDefault(e => !e.EsEstadoFinal);
		}

		private async Task<string?> MotivoNoEditableSesionAsync(SesionActividad sesion)
		{
			var estado = await _context.EstadosSesionActividad.AsNoTracking()
				.FirstAsync(e => e.EstadoSesionActividadId == sesion.EstadoSesionActividadId);
			if (estado.EsEstadoFinal)
				return "La clase está en un estado final y no se puede editar.";
			if (sesion.FechaHoraInicio <= DateTime.Now)
				return "La clase ya comenzó y no se puede editar.";
			return null;
		}

		// Responsable primero (EsResponsable = true) y luego los de apoyo, sin repetir personas.
		private static List<(int ColaboradorId, bool EsResponsable)> ColaboradoresDeseados(SesionFormViewModel modelo)
		{
			var lista = new List<(int, bool)>();
			if (modelo.ResponsableId.HasValue)
				lista.Add((modelo.ResponsableId.Value, true));

			foreach (var id in modelo.ApoyoIds.Distinct())
			{
				if (!lista.Any(x => x.Item1 == id))
					lista.Add((id, false));
			}

			return lista;
		}

		private async Task CargarListasSesionAsync(SesionFormViewModel modelo)
		{
			var actividad = await _context.Actividades.AsNoTracking()
				.FirstOrDefaultAsync(a => a.ActividadId == modelo.ActividadId);
			modelo.ActividadNombre = actividad?.Nombre;

			var espacios = await _context.Espacios.AsNoTracking()
				.Where(e => e.Activo)
				.OrderBy(e => e.Nombre)
				.ToListAsync();
			modelo.Espacios = espacios
				.Select(e => new SelectListItem(
					e.CapacidadMaxima.HasValue ? $"{e.Nombre} (capacidad {e.CapacidadMaxima})" : e.Nombre,
					e.EspacioId.ToString()))
				.ToList();

			modelo.Colaboradores = await ListarColaboradoresAsync();
		}

		private async Task ValidarSesionAsync(SesionFormViewModel modelo, long? sesionId)
		{
			// Los campos obligatorios ya fueron reportados por las anotaciones.
			if (!modelo.FechaHoraInicio.HasValue || !modelo.FechaHoraFin.HasValue ||
				!modelo.CupoMaximo.HasValue || !modelo.ResponsableId.HasValue)
				return;

			var inicio = modelo.FechaHoraInicio.Value;
			var fin = modelo.FechaHoraFin.Value;
			var cupo = modelo.CupoMaximo.Value;

			if (fin <= inicio)
				ModelState.AddModelError(nameof(modelo.FechaHoraFin), "El fin debe ser posterior al inicio.");
			else if (fin.Date != inicio.Date)
				ModelState.AddModelError(nameof(modelo.FechaHoraFin), "La clase debe terminar el mismo día.");

			if (inicio <= DateTime.Now)
				ModelState.AddModelError(nameof(modelo.FechaHoraInicio), "El inicio debe ser una fecha y hora futura.");

			// Sin fechas válidas no tiene sentido comprobar espacio ni instructores.
			if (!ModelState.IsValid) return;

			var ignorarSesion = sesionId ?? 0;

			if (modelo.EspacioId.HasValue)
			{
				var espacioId = modelo.EspacioId.Value;
				var espacio = await _context.Espacios.AsNoTracking()
					.FirstOrDefaultAsync(e => e.EspacioId == espacioId && e.Activo);

				if (espacio == null)
				{
					ModelState.AddModelError(nameof(modelo.EspacioId), "Seleccioná un espacio activo.");
				}
				else
				{
					if (espacio.CapacidadMaxima.HasValue && cupo > espacio.CapacidadMaxima.Value)
						ModelState.AddModelError(nameof(modelo.CupoMaximo),
							$"El cupo supera la capacidad del espacio ({espacio.CapacidadMaxima}).");

					var espacioOcupado = await _context.SesionesActividad.AsNoTracking().AnyAsync(s =>
						s.EspacioId == espacioId && s.SesionActividadId != ignorarSesion &&
						!s.Estado.EsEstadoFinal &&
						s.FechaHoraInicio < fin && s.FechaHoraFin > inicio);
					if (espacioOcupado)
						ModelState.AddModelError(nameof(modelo.EspacioId),
							"El espacio ya está ocupado por otra clase en ese horario.");
				}
			}

			// No se puede bajar el cupo por debajo de los inscritos que ya ocupan lugar.
			if (sesionId.HasValue)
			{
				var ocupados = await _context.InscripcionesActividad.AsNoTracking()
					.CountAsync(i => i.SesionActividadId == sesionId.Value && i.Estado.CuentaCupo);
				if (cupo < ocupados)
					ModelState.AddModelError(nameof(modelo.CupoMaximo),
						$"Ya hay {ocupados} inscritos: el cupo no puede ser menor.");
			}

			// Todos los instructores deben existir, estar activos y estar libres en ese horario.
			var instructores = ColaboradoresDeseados(modelo);
			var activos = (await ListarColaboradoresAsync()).Select(x => x.Value).ToHashSet();
			var nombres = await ObtenerNombresAsync(instructores.Select(x => x.ColaboradorId).ToArray());

			foreach (var (colaboradorId, esResponsable) in instructores)
			{
				var campo = esResponsable ? nameof(modelo.ResponsableId) : nameof(modelo.ApoyoIds);
				var nombre = nombres.GetValueOrDefault(colaboradorId, $"El colaborador {colaboradorId}");

				if (!activos.Contains(colaboradorId.ToString()))
				{
					ModelState.AddModelError(campo, $"{nombre} no está activo.");
					continue;
				}

				var problema = await ValidarDisponibilidadColaboradorAsync(
					colaboradorId, inicio, fin, ignorarSesionId: sesionId);
				if (problema != null)
					ModelState.AddModelError(campo, $"{nombre} {problema}");
			}
		}
	}
}
