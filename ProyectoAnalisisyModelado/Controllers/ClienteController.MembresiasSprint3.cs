using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoAnalisisyModelado.Models;
using ProyectoAnalisisyModelado.ViewModels;
using System.Data;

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
                .ThenByDescending(m => m.IdClienteMembresia)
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

        if (string.IsNullOrEmpty(usuarioId))
            return Challenge();

        var persona = await _context.Personas.AsNoTracking()
            .FirstOrDefaultAsync(p => p.UsuarioId == usuarioId && p.Activo);

        if (persona == null || !await _context.Clientes
            .AnyAsync(c => c.IdCliente == persona.PersonaId && c.CuentaActiva))
            return NotFound("No hay cliente activo asociado a la cuenta.");

        var plan = await _context.TiposMembresia.AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdTipoMembresia == planId);

        if (plan == null || plan.DuracionDias <= 0)
        {
            TempData["MembresiaError"] =
                "El plan seleccionado no está disponible.";

            return RedirectToAction(nameof(Membresia));
        }

        var hoy = DateTime.Today;

        await using var transaccion = await _context.Database
            .BeginTransactionAsync(IsolationLevel.Serializable);

        var tieneMembresiaActiva = await _context.ClienteMembresias
            .AnyAsync(m =>
                m.IdCliente == persona.PersonaId &&
                m.FechaVencimiento >= hoy &&
                m.EstadoMembresia.NombreEstado.ToUpper() == "ACTIVA");

        if (tieneMembresiaActiva)
        {
            TempData["MembresiaError"] =
                "Ya tenés una membresía activa.";

            return RedirectToAction(nameof(Membresia));
        }

        var pendiente = await _context.EstadosMembresia
            .AsNoTracking()
            .FirstOrDefaultAsync(e =>
                e.NombreEstado.ToUpper() == "PENDIENTE");

        var cancelada = await _context.EstadosMembresia
            .AsNoTracking()
            .FirstOrDefaultAsync(e =>
                e.NombreEstado.ToUpper() == "CANCELADA");

        if (pendiente == null || cancelada == null)
        {
            TempData["MembresiaError"] =
                "No se encontraron los estados de membresía requeridos.";

            return RedirectToAction(nameof(Membresia));
        }

        var solicitudesPendientes = await _context.ClienteMembresias
            .Where(m =>
                m.IdCliente == persona.PersonaId &&
                m.IdEstadoMembresia == pendiente.IdEstadoMembresia)
            .ToListAsync();

        if (solicitudesPendientes.Any(m =>
            m.IdTipoMembresia == planId))
        {
            TempData["MembresiaError"] =
                "Ya tenés una solicitud pendiente para este plan.";

            return RedirectToAction(nameof(Membresia));
        }

        foreach (var solicitud in solicitudesPendientes)
        {
            solicitud.IdEstadoMembresia =
                cancelada.IdEstadoMembresia;

            await _context.Database.ExecuteSqlInterpolatedAsync($@"
            INSERT INTO dbo.HistorialEstadoMembresia
            (
                MembresiaClienteId,
                EstadoMembresiaId,
                FechaCambio,
                UsuarioId,
                Observacion
            )
            VALUES
            (
                {solicitud.IdClienteMembresia},
                {cancelada.IdEstadoMembresia},
                SYSUTCDATETIME(),
                {usuarioId},
                'SUSTITUIDA_POR_CLIENTE'
            )");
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

        await transaccion.CommitAsync();

        TempData["MembresiaOk"] =
            solicitudesPendientes.Count > 0
            ? "Tu membresía fue sustituida. La nueva solicitud está pendiente de aprobación."
            : "Tu solicitud está pendiente de aprobación por el administrador.";

        return RedirectToAction(nameof(Membresia));
    }
}
