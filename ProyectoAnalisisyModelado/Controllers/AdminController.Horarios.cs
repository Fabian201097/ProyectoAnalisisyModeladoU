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
		// SCRUM-27 - Pantalla de horarios y espacios
		// ============================================
		[HttpGet]
		public async Task<IActionResult> Horarios(int? colaboradorId)
		{
			var espacios = await _context.Espacios.AsNoTracking()
				.OrderByDescending(e => e.Activo).ThenBy(e => e.Nombre)
				.Select(e => new EspacioListadoViewModel
				{
					EspacioId = e.EspacioId,
					Nombre = e.Nombre,
					Descripcion = e.Descripcion,
					CapacidadMaxima = e.CapacidadMaxima,
					Activo = e.Activo
				})
				.ToListAsync();

			var consulta = from h in _context.HorariosColaborador.AsNoTracking()
						   join p in _context.Personas.AsNoTracking() on h.ColaboradorId equals p.PersonaId
						   select new { h, p };

			if (colaboradorId.HasValue)
				consulta = consulta.Where(x => x.h.ColaboradorId == colaboradorId.Value);

			var filas = await consulta
				.OrderBy(x => x.p.Nombre).ThenBy(x => x.h.DiaSemana).ThenBy(x => x.h.HoraInicio)
				.Select(x => new
				{
					x.h.HorarioColaboradorId,
					x.h.ColaboradorId,
					x.p.Nombre,
					x.p.PrimerApellido,
					x.h.DiaSemana,
					x.h.HoraInicio,
					x.h.HoraFin,
					x.h.VigenteDesde,
					x.h.VigenteHasta,
					x.h.Activo
				})
				.ToListAsync();

			// Servicios activos que atiende cada colaborador (solo lectura).
			var idsColaboradores = filas.Select(f => f.ColaboradorId).Distinct().ToList();
			var servicios = await (from cs in _context.ColaboradoresServicio.AsNoTracking()
								   join s in _context.Servicios.AsNoTracking() on cs.ServicioId equals s.ServicioId
								   where cs.Activo && idsColaboradores.Contains(cs.ColaboradorId)
								   orderby s.Nombre
								   select new { cs.ColaboradorId, s.Nombre })
								  .ToListAsync();
			var serviciosPorColaborador = servicios
				.GroupBy(x => x.ColaboradorId)
				.ToDictionary(g => g.Key, g => string.Join(", ", g.Select(x => x.Nombre)));

			var modelo = new HorariosAdminViewModel
			{
				ColaboradorId = colaboradorId,
				Espacios = espacios,
				Colaboradores = await ListarColaboradoresAsync(),
				Horarios = filas.Select(f => new HorarioListadoViewModel
				{
					HorarioColaboradorId = f.HorarioColaboradorId,
					Colaborador = UnirNombre(f.Nombre, f.PrimerApellido),
					Dia = DiasSemana.Nombre(f.DiaSemana),
					HoraInicio = f.HoraInicio,
					HoraFin = f.HoraFin,
					VigenteDesde = f.VigenteDesde,
					VigenteHasta = f.VigenteHasta,
					Activo = f.Activo,
					Servicios = serviciosPorColaborador.GetValueOrDefault(f.ColaboradorId, "Sin servicios asignados")
				}).ToList()
			};

			return View(modelo);
		}

		// ============================================
		// SCRUM-27 - Espacios físicos (crear / editar / activar)
		// ============================================
		[HttpGet]
		public IActionResult CrearEspacio() => View("EspacioForm", new EspacioFormViewModel());

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> CrearEspacio(EspacioFormViewModel modelo)
		{
			await ValidarEspacioAsync(modelo);
			if (!ModelState.IsValid) return View("EspacioForm", modelo);

			_context.Espacios.Add(new Espacio
			{
				Nombre = modelo.Nombre.Trim(),
				Descripcion = string.IsNullOrWhiteSpace(modelo.Descripcion) ? null : modelo.Descripcion.Trim(),
				CapacidadMaxima = modelo.CapacidadMaxima,
				Activo = modelo.Activo
			});
			await _context.SaveChangesAsync();

			TempData["HorariosOk"] = $"El espacio \"{modelo.Nombre.Trim()}\" se creó correctamente.";
			return RedirectToAction(nameof(Horarios));
		}

		[HttpGet]
		public async Task<IActionResult> EditarEspacio(short id)
		{
			var espacio = await _context.Espacios.AsNoTracking().FirstOrDefaultAsync(e => e.EspacioId == id);
			if (espacio == null) return NotFound();

			return View("EspacioForm", new EspacioFormViewModel
			{
				EspacioId = espacio.EspacioId,
				Nombre = espacio.Nombre,
				Descripcion = espacio.Descripcion,
				CapacidadMaxima = espacio.CapacidadMaxima,
				Activo = espacio.Activo
			});
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> EditarEspacio(EspacioFormViewModel modelo)
		{
			var espacio = await _context.Espacios.FirstOrDefaultAsync(e => e.EspacioId == modelo.EspacioId);
			if (espacio == null) return NotFound();

			await ValidarEspacioAsync(modelo);
			if (!ModelState.IsValid) return View("EspacioForm", modelo);

			espacio.Nombre = modelo.Nombre.Trim();
			espacio.Descripcion = string.IsNullOrWhiteSpace(modelo.Descripcion) ? null : modelo.Descripcion.Trim();
			espacio.CapacidadMaxima = modelo.CapacidadMaxima;
			espacio.Activo = modelo.Activo;
			await _context.SaveChangesAsync();

			TempData["HorariosOk"] = $"El espacio \"{espacio.Nombre}\" se actualizó correctamente.";
			return RedirectToAction(nameof(Horarios));
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> CambiarEstadoEspacio(short id)
		{
			var espacio = await _context.Espacios.FirstOrDefaultAsync(e => e.EspacioId == id);
			if (espacio == null) return NotFound();

			if (espacio.Activo && await TieneSesionesFuturasAsync(espacio.EspacioId))
			{
				TempData["HorariosError"] =
					$"No se puede desactivar \"{espacio.Nombre}\": tiene clases programadas. Reubicá o cancelá esas clases primero.";
				return RedirectToAction(nameof(Horarios));
			}

			espacio.Activo = !espacio.Activo;
			await _context.SaveChangesAsync();

			TempData["HorariosOk"] = $"El espacio \"{espacio.Nombre}\" ahora está {(espacio.Activo ? "activo" : "inactivo")}.";
			return RedirectToAction(nameof(Horarios));
		}

		private Task<bool> TieneSesionesFuturasAsync(short espacioId)
		{
			var ahora = DateTime.Now;
			return _context.SesionesActividad.AsNoTracking().AnyAsync(s =>
				s.EspacioId == espacioId && s.FechaHoraInicio > ahora && !s.Estado.EsEstadoFinal);
		}

		private async Task ValidarEspacioAsync(EspacioFormViewModel modelo)
		{
			var nombre = modelo.Nombre?.Trim();
			if (string.IsNullOrWhiteSpace(nombre)) return;

			var repetido = await _context.Espacios.AsNoTracking()
				.AnyAsync(e => e.Nombre == nombre && e.EspacioId != modelo.EspacioId);
			if (repetido)
				ModelState.AddModelError(nameof(modelo.Nombre), "Ya existe un espacio con ese nombre.");

			if (!modelo.Activo && modelo.EspacioId != 0 && await TieneSesionesFuturasAsync(modelo.EspacioId))
				ModelState.AddModelError(nameof(modelo.Activo),
					"No se puede desactivar el espacio: tiene clases programadas.");
		}

		// ============================================
		// SCRUM-27 - Horarios de colaboradores (crear / editar / activar)
		// ============================================
		[HttpGet]
		public async Task<IActionResult> CrearHorario()
		{
			var modelo = new HorarioFormViewModel();
			await CargarListasHorarioAsync(modelo);
			return View("HorarioForm", modelo);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> CrearHorario(HorarioFormViewModel modelo)
		{
			await ValidarHorarioAsync(modelo);
			if (!ModelState.IsValid)
			{
				await CargarListasHorarioAsync(modelo);
				return View("HorarioForm", modelo);
			}

			_context.HorariosColaborador.Add(new HorarioColaborador
			{
				ColaboradorId = modelo.ColaboradorId!.Value,
				DiaSemana = modelo.DiaSemana!.Value,
				HoraInicio = modelo.HoraInicio!.Value,
				HoraFin = modelo.HoraFin!.Value,
				VigenteDesde = modelo.VigenteDesde?.Date,
				VigenteHasta = modelo.VigenteHasta?.Date,
				Activo = modelo.Activo
			});
			await _context.SaveChangesAsync();

			TempData["HorariosOk"] = "El horario se creó correctamente.";
			return RedirectToAction(nameof(Horarios));
		}

		[HttpGet]
		public async Task<IActionResult> EditarHorario(int id)
		{
			var horario = await _context.HorariosColaborador.AsNoTracking()
				.FirstOrDefaultAsync(h => h.HorarioColaboradorId == id);
			if (horario == null) return NotFound();

			var modelo = new HorarioFormViewModel
			{
				HorarioColaboradorId = horario.HorarioColaboradorId,
				ColaboradorId = horario.ColaboradorId,
				DiaSemana = horario.DiaSemana,
				HoraInicio = horario.HoraInicio,
				HoraFin = horario.HoraFin,
				VigenteDesde = horario.VigenteDesde,
				VigenteHasta = horario.VigenteHasta,
				Activo = horario.Activo
			};
			await CargarListasHorarioAsync(modelo);
			return View("HorarioForm", modelo);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> EditarHorario(HorarioFormViewModel modelo)
		{
			var horario = await _context.HorariosColaborador
				.FirstOrDefaultAsync(h => h.HorarioColaboradorId == modelo.HorarioColaboradorId);
			if (horario == null) return NotFound();

			await ValidarHorarioAsync(modelo);
			if (!ModelState.IsValid)
			{
				await CargarListasHorarioAsync(modelo);
				return View("HorarioForm", modelo);
			}

			horario.ColaboradorId = modelo.ColaboradorId!.Value;
			horario.DiaSemana = modelo.DiaSemana!.Value;
			horario.HoraInicio = modelo.HoraInicio!.Value;
			horario.HoraFin = modelo.HoraFin!.Value;
			horario.VigenteDesde = modelo.VigenteDesde?.Date;
			horario.VigenteHasta = modelo.VigenteHasta?.Date;
			horario.Activo = modelo.Activo;
			await _context.SaveChangesAsync();

			TempData["HorariosOk"] = "El horario se actualizó correctamente.";
			return RedirectToAction(nameof(Horarios));
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> CambiarEstadoHorario(int id)
		{
			var horario = await _context.HorariosColaborador
				.FirstOrDefaultAsync(h => h.HorarioColaboradorId == id);
			if (horario == null) return NotFound();

			// Al reactivar, se vuelve a comprobar que no choque con otro horario activo.
			if (!horario.Activo)
			{
				var choque = await ExisteChoqueHorarioAsync(
					horario.ColaboradorId, horario.DiaSemana, horario.HoraInicio, horario.HoraFin,
					horario.VigenteDesde, horario.VigenteHasta, horario.HorarioColaboradorId);
				if (choque)
				{
					TempData["HorariosError"] = "No se puede activar: se superpone con otro horario activo del colaborador.";
					return RedirectToAction(nameof(Horarios));
				}
			}

			horario.Activo = !horario.Activo;
			await _context.SaveChangesAsync();

			TempData["HorariosOk"] = $"El horario ahora está {(horario.Activo ? "activo" : "inactivo")}.";
			return RedirectToAction(nameof(Horarios));
		}

		private async Task CargarListasHorarioAsync(HorarioFormViewModel modelo)
		{
			modelo.Colaboradores = await ListarColaboradoresAsync();
			modelo.Dias = DiasSemana.Todos
				.Select(d => new SelectListItem(d.Nombre, d.Valor.ToString()))
				.ToList();
		}

		private async Task ValidarHorarioAsync(HorarioFormViewModel modelo)
		{
			// Los campos obligatorios ya fueron reportados por las anotaciones.
			if (!modelo.ColaboradorId.HasValue || !modelo.DiaSemana.HasValue ||
				!modelo.HoraInicio.HasValue || !modelo.HoraFin.HasValue)
				return;

			var colaboradorId = modelo.ColaboradorId.Value;
			var colaboradorValido = await _context.Colaboradores.AsNoTracking()
				.AnyAsync(c => c.ColaboradorId == colaboradorId && c.Activo);
			if (!colaboradorValido)
				ModelState.AddModelError(nameof(modelo.ColaboradorId), "Seleccioná un colaborador activo.");

			if (!DiasSemana.Todos.Any(d => d.Valor == modelo.DiaSemana.Value))
				ModelState.AddModelError(nameof(modelo.DiaSemana), "Seleccioná un día válido.");

			if (modelo.HoraInicio.Value < TimeSpan.Zero || modelo.HoraInicio.Value >= TimeSpan.FromDays(1) ||
				modelo.HoraFin.Value <= TimeSpan.Zero || modelo.HoraFin.Value >= TimeSpan.FromDays(1))
			{
				ModelState.AddModelError(nameof(modelo.HoraFin), "Las horas deben estar dentro del mismo día.");
			}
			else if (modelo.HoraFin.Value <= modelo.HoraInicio.Value)
			{
				ModelState.AddModelError(nameof(modelo.HoraFin), "La hora de fin debe ser posterior a la de inicio.");
			}

			if (modelo.VigenteDesde.HasValue && modelo.VigenteHasta.HasValue &&
				modelo.VigenteHasta.Value.Date < modelo.VigenteDesde.Value.Date)
			{
				ModelState.AddModelError(nameof(modelo.VigenteHasta),
					"La fecha final no puede ser anterior a la inicial.");
			}

			if (ModelState.IsValid && modelo.Activo)
			{
				var choque = await ExisteChoqueHorarioAsync(
					colaboradorId, modelo.DiaSemana.Value, modelo.HoraInicio.Value, modelo.HoraFin.Value,
					modelo.VigenteDesde?.Date, modelo.VigenteHasta?.Date, modelo.HorarioColaboradorId);
				if (choque)
					ModelState.AddModelError(string.Empty,
						"El horario se superpone con otro horario activo de ese colaborador para el mismo día.");
			}
		}

		// Dos horarios chocan si comparten día, se cruzan en horas y sus vigencias se cruzan
		// (una vigencia vacía significa "sin límite").
		private async Task<bool> ExisteChoqueHorarioAsync(
			int colaboradorId, byte dia, TimeSpan horaInicio, TimeSpan horaFin,
			DateTime? vigenteDesde, DateTime? vigenteHasta, int ignorarId)
		{
			var consulta = _context.HorariosColaborador.AsNoTracking().Where(h =>
				h.ColaboradorId == colaboradorId && h.Activo && h.DiaSemana == dia &&
				h.HorarioColaboradorId != ignorarId &&
				h.HoraInicio < horaFin && h.HoraFin > horaInicio);

			if (vigenteHasta.HasValue)
			{
				var hasta = vigenteHasta.Value;
				consulta = consulta.Where(h => h.VigenteDesde == null || h.VigenteDesde <= hasta);
			}

			if (vigenteDesde.HasValue)
			{
				var desde = vigenteDesde.Value;
				consulta = consulta.Where(h => h.VigenteHasta == null || h.VigenteHasta >= desde);
			}

			return await consulta.AnyAsync();
		}
	}
}
