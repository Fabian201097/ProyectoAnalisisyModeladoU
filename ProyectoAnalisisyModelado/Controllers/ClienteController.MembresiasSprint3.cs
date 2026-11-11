using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoAnalisisyModelado.Models;
using ProyectoAnalisisyModelado.ViewModels;

namespace ProyectoAnalisisyModelado.Controllers;

public partial class ClienteController
{
    [Authorize(Roles = "Cliente")]
    [HttpGet]
    public async Task<IActionResult> Membresia()
    {
        var usuarioId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(usuarioId)) return Challenge();

        var persona = await _context.Personas.AsNoTracking()
            .FirstOrDefaultAsync(p => p.UsuarioId == usuarioId && p.Activo);
        if (persona == null || !await _context.Clientes
                .AnyAsync(c => c.IdCliente == persona.PersonaId && c.CuentaActiva))
            return NotFound("No hay cliente activo asociado a la cuenta.");

        var modelo = new MembresiasSprint3ViewModel
        {
            Planes = await _context.TiposMembresia.AsNoTracking()
                .OrderBy(p => p.Precio).ToListAsync(),
            Historial = await _context.ClienteMembresias.AsNoTracking()
                .Include(m => m.TipoMembresia)
                .Include(m => m.EstadoMembresia)
                .Where(m => m.IdCliente == persona.PersonaId)
                .OrderByDescending(m => m.FechaInicio)
                .ToListAsync()
        };
        return View(modelo);
    }

    [Authorize(Roles = "Cliente")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SeleccionarPlan(int planId)
    {
        var usuarioId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(usuarioId)) return Challenge();

        var persona = await _context.Personas.AsNoTracking()
            .FirstOrDefaultAsync(p => p.UsuarioId == usuarioId && p.Activo);
        if (persona == null || !await _context.Clientes
                .AnyAsync(c => c.IdCliente == persona.PersonaId && c.CuentaActiva))
            return NotFound("No hay cliente activo asociado a la cuenta.");

        var plan = await _context.TiposMembresia.AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdTipoMembresia == planId);
        if (plan == null || plan.DuracionDias <= 0)
        {
            TempData["MembresiaError"] = "El plan seleccionado no está disponible.";
            return RedirectToAction(nameof(Membresia));
        }

        var hoy = DateTime.Today;
        var tieneSolicitudVigente = await _context.ClienteMembresias
            .Include(m => m.EstadoMembresia)
            .AnyAsync(m => m.IdCliente == persona.PersonaId &&
                m.FechaVencimiento >= hoy &&
                (m.EstadoMembresia.NombreEstado.ToUpper().Contains("PENDIENTE") ||
                 m.EstadoMembresia.NombreEstado.ToUpper().Contains("ACTIVA")));
        if (tieneSolicitudVigente)
        {
            TempData["MembresiaError"] = "Ya tenés una membresía activa o una solicitud pendiente. No podés solicitar otra todavía.";
            return RedirectToAction(nameof(Membresia));
        }

        // No se activa una membresía sin pago: se crea como pendiente.
        var pendiente = await _context.EstadosMembresia.AsNoTracking()
            .FirstOrDefaultAsync(e => e.NombreEstado.ToUpper().Contains("PENDIENTE"));
        if (pendiente == null)
        {
            TempData["MembresiaError"] = "No existe un estado de membresía Pendiente configurado. Consultá con administración.";
            return RedirectToAction(nameof(Membresia));
        }

        _context.ClienteMembresias.Add(new ClienteMembresia
        {
            IdCliente = persona.PersonaId,
            IdTipoMembresia = plan.IdTipoMembresia,
            IdEstadoMembresia = pendiente.IdEstadoMembresia,
            FechaInicio = hoy,
            FechaVencimiento = hoy.AddDays(plan.DuracionDias),
            PrecioAplicado = plan.Precio
        });
        await _context.SaveChangesAsync();
        TempData["MembresiaOk"] = "Solicitud de membresía registrada. Queda pendiente de confirmación del pago.";
        return RedirectToAction(nameof(Membresia));
    }
}
