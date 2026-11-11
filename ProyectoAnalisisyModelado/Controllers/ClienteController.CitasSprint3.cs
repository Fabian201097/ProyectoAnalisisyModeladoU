using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoAnalisisyModelado.Infrastructure;
using ProyectoAnalisisyModelado.Models;
using ProyectoAnalisisyModelado.ViewModels;
namespace ProyectoAnalisisyModelado.Controllers;
public partial class ClienteController
{
    private async Task<int?> ClienteActualSprint3()
    {
        var id = _userManager.GetUserId(User);
        if (id == null) return null;
        var persona = await _context.Personas.AsNoTracking()
            .FirstOrDefaultAsync(p => p.UsuarioId == id && p.Activo);
        if (persona == null) return null;
        return await _context.Clientes.AnyAsync(c => c.IdCliente == persona.PersonaId && c.CuentaActiva)
            ? persona.PersonaId : null;
    }

    [HttpGet, Authorize(Roles = "Cliente")]
    public async Task<IActionResult> Citas()
    {
        var clienteId = await ClienteActualSprint3();
        if (clienteId == null) return NotFound("No existe un perfil de cliente activo.");
        var consulta = await (from c in _context.Citas.AsNoTracking()
            join s in _context.Servicios on c.ServicioId equals s.ServicioId
            join e in _context.EstadosCita on c.EstadoCitaId equals e.EstadoCitaId
            join p in _context.Personas on c.ColaboradorId equals p.PersonaId
            where c.ClienteId == clienteId.Value
            orderby c.FechaHoraInicio descending
            select new { c.CitaId, c.FechaHoraInicio, c.FechaHoraFin, c.EstadoCitaId,
                         Servicio = s.Nombre, Estado = e.Nombre, e.EsEstadoFinal,
                         Colaborador = p.Nombre + " " + p.PrimerApellido })
            .Take(100).ToListAsync();
        var colaboradores = await (from cs in _context.ColaboradoresServicio.AsNoTracking()
            join p in _context.Personas.AsNoTracking() on cs.ColaboradorId equals p.PersonaId
            where cs.Activo && p.Activo
            select new ColaboradorOpcionSprint3 { Id = p.PersonaId, Nombre = p.Nombre + " " + p.PrimerApellido })
            .Distinct().OrderBy(x => x.Nombre).ToListAsync();
        var modelo = new CitasClienteSprint3ViewModel {
            Citas = consulta.Select(x => new CitaFilaSprint3 {
                Id = x.CitaId, Inicio = x.FechaHoraInicio, Fin = x.FechaHoraFin,
                Estado = x.Estado, Servicio = x.Servicio, Colaborador = x.Colaborador,
                Cancelable = !x.EsEstadoFinal && x.FechaHoraInicio > DateTime.Now
            }).ToList(),
            Servicios = await _context.Servicios.AsNoTracking().Where(s => s.Activo && s.RequiereCita)
                .OrderBy(s => s.Nombre).ToListAsync(),
            Colaboradores = colaboradores,
            Asignaciones = await _context.ColaboradoresServicio.AsNoTracking()
                .Where(cs => cs.Activo)
                .Join(_context.Personas.AsNoTracking().Where(p => p.Activo),
                    cs => cs.ColaboradorId, p => p.PersonaId,
                    (cs, p) => new ServicioColaboradorSprint3 { ServicioId = cs.ServicioId, ColaboradorId = cs.ColaboradorId })
                .ToListAsync()
        };
        return View(modelo);
    }

    [HttpPost, Authorize(Roles = "Cliente"), ValidateAntiForgeryToken]
    public async Task<IActionResult> AgendarCita(int servicioId, int colaboradorId, DateTime inicio, string? observacion)
    {
        var clienteId = await ClienteActualSprint3();
        if (clienteId == null) return Forbid();
        var servicio = await _context.Servicios.AsNoTracking()
            .FirstOrDefaultAsync(s => s.ServicioId == servicioId && s.Activo && s.RequiereCita);
        if (servicio == null || servicio.DuracionMinutos <= 0 || colaboradorId <= 0 ||
            inicio <= DateTime.Now || inicio > DateTime.Now.AddMonths(3) || (observacion?.Length ?? 0) > 500)
        { TempData["CitasError"] = "Revisá los datos de la cita y la fecha."; return RedirectToAction(nameof(Citas)); }
        var fin = inicio.AddMinutes(servicio.DuracionMinutos);
        var atiende = await _context.ColaboradoresServicio.AnyAsync(cs => cs.ColaboradorId == colaboradorId && cs.ServicioId == servicioId && cs.Activo);
        var dia = DiasSemana.DesdeFecha(inicio);
        var enHorario = await _context.HorariosColaborador.AnyAsync(h => h.ColaboradorId == colaboradorId && h.Activo && h.DiaSemana == dia
            && h.HoraInicio <= inicio.TimeOfDay && h.HoraFin >= fin.TimeOfDay
            && (h.VigenteDesde == null || h.VigenteDesde <= inicio.Date)
            && (h.VigenteHasta == null || h.VigenteHasta >= inicio.Date));
        var bloqueado = await _context.BloqueosHorario.AnyAsync(b => b.ColaboradorId == colaboradorId && b.Activo && b.FechaInicio < fin && b.FechaFin > inicio);
        var ocupado = await (from c in _context.Citas
            join e in _context.EstadosCita on c.EstadoCitaId equals e.EstadoCitaId
            where !e.EsEstadoFinal && c.FechaHoraInicio < fin && c.FechaHoraFin > inicio
                && (c.ColaboradorId == colaboradorId || c.ClienteId == clienteId.Value)
            select c.CitaId).AnyAsync();
        var estado = await _context.EstadosCita.AsNoTracking().Where(e => e.Activo && !e.EsEstadoFinal)
            .OrderBy(e => e.EstadoCitaId).FirstOrDefaultAsync();
        if (!atiende) {
            TempData["CitasError"] = "El profesional elegido no atiende ese servicio. Seleccioná otro profesional.";
            return RedirectToAction(nameof(Citas));
        }
        if (!enHorario) {
            TempData["CitasError"] = "El profesional no tiene un horario de atención activo para ese día y hora, o la cita supera el horario de salida. Consultá los horarios configurados en Administración.";
            return RedirectToAction(nameof(Citas));
        }
        if (bloqueado) {
            TempData["CitasError"] = "Ese horario está bloqueado para el profesional. Elegí otro horario.";
            return RedirectToAction(nameof(Citas));
        }
        if (ocupado) {
            TempData["CitasError"] = "Ya existe una cita que coincide con ese horario para el profesional o para tu cuenta.";
            return RedirectToAction(nameof(Citas));
        }
        if (estado == null) {
            TempData["CitasError"] = "No hay un estado inicial de cita activo configurado. Revisá el catálogo EstadoCita.";
            return RedirectToAction(nameof(Citas));
        }
        _context.Citas.Add(new Cita { ClienteId = clienteId.Value, ColaboradorId = colaboradorId,
            ServicioId = servicioId, EstadoCitaId = estado.EstadoCitaId, FechaHoraInicio = inicio,
            FechaHoraFin = fin, ObservacionCliente = observacion?.Trim(), FechaCreacion = DateTime.Now });
        await _context.SaveChangesAsync();
        TempData["CitasOk"] = "Cita agendada correctamente.";
        return RedirectToAction(nameof(Citas));
    }

    [HttpPost, Authorize(Roles = "Cliente"), ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelarMiCita(long id)
    {
        var clienteId = await ClienteActualSprint3();
        if (clienteId == null) return Forbid();
        var cita = await _context.Citas.FirstOrDefaultAsync(c => c.CitaId == id && c.ClienteId == clienteId.Value);
        if (cita == null) return NotFound();
        var actual = await _context.EstadosCita.AsNoTracking().FirstOrDefaultAsync(e => e.EstadoCitaId == cita.EstadoCitaId);
        var cancelado = await _context.EstadosCita.AsNoTracking().FirstOrDefaultAsync(e => e.Activo && (e.Codigo == CodigosEstado.CitaCancelada || e.Nombre.ToUpper().Contains("CANCEL")));
        if (actual == null || actual.EsEstadoFinal || cita.FechaHoraInicio <= DateTime.Now || cancelado == null) {
            TempData["CitasError"] = actual == null ? "No existe el estado actual de la cita." :
                actual.EsEstadoFinal ? "La cita ya tiene un estado final." :
                cita.FechaHoraInicio <= DateTime.Now ? "Solo se pueden cancelar citas futuras." :
                "No existe un estado Cancelada activo en el catálogo EstadoCita.";
            return RedirectToAction(nameof(Citas));
        }
        cita.EstadoCitaId = cancelado.EstadoCitaId;
        cita.MotivoCancelacion = "Cancelada por el cliente";
        cita.FechaModificacion = DateTime.Now;
        _context.HistorialesEstadoCita.Add(new HistorialEstadoCita {
            CitaId = cita.CitaId, EstadoCitaId = cancelado.EstadoCitaId,
            FechaCambio = DateTime.Now, UsuarioId = _userManager.GetUserId(User),
            Observacion = "Cancelada por el cliente"
        });
        await _context.SaveChangesAsync();
        TempData["CitasOk"] = "Cita cancelada.";
        return RedirectToAction(nameof(Citas));
    }
}
