using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using ProyectoAnalisisyModelado.Data;
using ProyectoAnalisisyModelado.Models;
using ProyectoAnalisisyModelado.Infrastructure;

namespace ProyectoAnalisisyModelado.Controllers;

public class AgendaSprint3ViewModel
{
	public List<HorarioColaborador> Horarios { get; set; } = new();
	public List<CitaAgendaSprint3> Citas { get; set; } = new();
}
public class CitaAgendaSprint3
{
	public long Id { get; set; }
	public string Cliente { get; set; } = "";
	public string Servicio { get; set; } = "";
	public string Estado { get; set; } = "";
	public DateTime Inicio { get; set; }
	public DateTime Fin { get; set; }
	public bool Editable { get; set; }
}
[Authorize(Roles = "Colaborador")]
public class AgendaSprint3Controller : Controller
{
	private readonly AppDbContext _db;
	private readonly UserManager<IdentityUser> _users;
	public AgendaSprint3Controller(AppDbContext db, UserManager<IdentityUser> users) { _db = db; _users = users; }
	private async Task<int?> PersonaActual()
	{
		var id = _users.GetUserId(User); if (string.IsNullOrEmpty(id)) return null;
		return await _db.Personas.AsNoTracking().Where(p => p.UsuarioId == id && p.Activo)
			.Select(p => (int?)p.PersonaId).FirstOrDefaultAsync();
	}
	[HttpGet]
	public async Task<IActionResult> Index()
	{
		var id = await PersonaActual(); if (id == null || !await _db.Colaboradores.AnyAsync(c => c.ColaboradorId == id.Value && c.Activo))
			return View("SinVinculo");
		var filas = await (from c in _db.Citas.AsNoTracking()
						   join p in _db.Personas on c.ClienteId equals p.PersonaId
						   join s in _db.Servicios on c.ServicioId equals s.ServicioId
						   join e in _db.EstadosCita on c.EstadoCitaId equals e.EstadoCitaId
						   where c.ColaboradorId == id.Value
						   orderby c.FechaHoraInicio descending
						   select new
						   {
							   c.CitaId,
							   Inicio = c.FechaHoraInicio,
							   Fin = c.FechaHoraFin,
							   Cliente = p.Nombre + " " + p.PrimerApellido,
							   Servicio = s.Nombre,
							   Estado = e.Nombre,
							   e.EsEstadoFinal
						   }).Take(80).ToListAsync();
		return View(new AgendaSprint3ViewModel
		{
			Horarios = await _db.HorariosColaborador.AsNoTracking().Where(h => h.ColaboradorId == id).OrderBy(h => h.DiaSemana).ThenBy(h => h.HoraInicio).ToListAsync(),
			Citas = filas.Select(c => new CitaAgendaSprint3
			{
				Id = c.CitaId,
				Inicio = c.Inicio,
				Fin = c.Fin,
				Cliente = c.Cliente,
				Servicio = c.Servicio,
				Estado = c.Estado,
				Editable = !c.EsEstadoFinal && c.Inicio > DateTime.Now
			}).ToList()
		});
	}
	[HttpPost, ValidateAntiForgeryToken]
	public async Task<IActionResult> GuardarHorario(
		[BindRequired] int id, byte dia, [BindRequired] TimeSpan inicio, [BindRequired] TimeSpan fin)
	{
		var persona = await PersonaActual(); if (persona == null || !await _db.Colaboradores.AnyAsync(c => c.ColaboradorId == persona && c.Activo)) return Forbid();
		if (!ModelState.IsValid || id < 0 || dia < 1 || dia > 7 || inicio >= fin || inicio < TimeSpan.Zero || fin >= TimeSpan.FromDays(1))
		{ TempData["S3Error"] = "Día y horas inválidos."; return RedirectToAction(nameof(Index)); }
		var traslape = await _db.HorariosColaborador.AnyAsync(h => h.ColaboradorId == persona && h.HorarioColaboradorId != id && h.Activo &&
			 h.DiaSemana == dia && h.HoraInicio < fin && h.HoraFin > inicio &&
			 (h.VigenteHasta == null || h.VigenteHasta >= DateTime.Today) && (h.VigenteDesde == null || h.VigenteDesde <= DateTime.Today));
		if (traslape) { TempData["S3Error"] = "Se superpone con otro horario activo."; return RedirectToAction(nameof(Index)); }
		if (id == 0) { _db.HorariosColaborador.Add(new HorarioColaborador { ColaboradorId = persona.Value, DiaSemana = dia, HoraInicio = inicio, HoraFin = fin, Activo = true }); }
		else
		{
			var horario = await _db.HorariosColaborador.FirstOrDefaultAsync(h => h.HorarioColaboradorId == id && h.ColaboradorId == persona);
			if (horario == null) return NotFound();
			horario.DiaSemana = dia; horario.HoraInicio = inicio; horario.HoraFin = fin;
		}
		await _db.SaveChangesAsync();
		TempData["S3Ok"] = "Horario actualizado."; return RedirectToAction(nameof(Index));
	}
	[HttpPost, ValidateAntiForgeryToken]
	public async Task<IActionResult> Reprogramar(long id, DateTime nuevoInicio)
	{
		var persona = await PersonaActual(); if (persona == null) return Forbid();
		var cita = await _db.Citas.FirstOrDefaultAsync(c => c.CitaId == id && c.ColaboradorId == persona);
		if (cita == null) return NotFound();
		var estado = await _db.EstadosCita.AsNoTracking().FirstOrDefaultAsync(e => e.EstadoCitaId == cita.EstadoCitaId);
		if (estado == null || estado.EsEstadoFinal || cita.FechaHoraInicio <= DateTime.Now || nuevoInicio <= DateTime.Now || nuevoInicio > DateTime.Now.AddMonths(3))
		{ TempData["S3Error"] = "La cita no se puede reprogramar."; return RedirectToAction(nameof(Index)); }
		var duracion = cita.FechaHoraFin - cita.FechaHoraInicio;
		if (duracion <= TimeSpan.Zero) { TempData["S3Error"] = "Duración inválida."; return RedirectToAction(nameof(Index)); }
		var nuevoFin = nuevoInicio + duracion;
		var dia = DiasSemana.DesdeFecha(nuevoInicio);
		var horario = await _db.HorariosColaborador.AnyAsync(h => h.ColaboradorId == persona && h.Activo && h.DiaSemana == dia &&
		  h.HoraInicio <= nuevoInicio.TimeOfDay && h.HoraFin >= nuevoFin.TimeOfDay &&
		  (h.VigenteDesde == null || h.VigenteDesde <= nuevoInicio.Date) &&
		  (h.VigenteHasta == null || h.VigenteHasta >= nuevoInicio.Date));
		var bloqueado = await _db.BloqueosHorario.AnyAsync(b => b.ColaboradorId == persona && b.Activo && b.FechaInicio < nuevoFin && b.FechaFin > nuevoInicio);
		var conflicto = await _db.Citas.Join(_db.EstadosCita, c => c.EstadoCitaId, e => e.EstadoCitaId, (c, e) => new { c, e })
			.AnyAsync(x => x.c.CitaId != id && !x.e.EsEstadoFinal && x.c.FechaHoraInicio < nuevoFin && x.c.FechaHoraFin > nuevoInicio &&
			  (x.c.ColaboradorId == persona || x.c.ClienteId == cita.ClienteId));
		if (!horario || bloqueado || conflicto)
		{ TempData["S3Error"] = "Nuevo horario fuera de disponibilidad, bloqueado u ocupado."; return RedirectToAction(nameof(Index)); }
		cita.FechaHoraInicio = nuevoInicio; cita.FechaHoraFin = nuevoFin; cita.FechaModificacion = DateTime.Now;
		await _db.SaveChangesAsync();
		TempData["S3Ok"] = "Cita reprogramada. Verificá el cambio desde el cliente.";
		return RedirectToAction(nameof(Index));
	}
}
