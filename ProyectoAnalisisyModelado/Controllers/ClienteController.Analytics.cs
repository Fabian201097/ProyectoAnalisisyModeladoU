using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoAnalisisyModelado.Models;
using ProyectoAnalisisyModelado.ViewModel;

namespace ProyectoAnalisisyModelado.Controllers;

public partial class ClienteController
{
    [Authorize(Roles = "Cliente")]
    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        var clienteId = await ObtenerClienteActivoIdAsync();
        if (clienteId == null) return NotFound("No se encontró un perfil de cliente activo para esta cuenta.");

        var usuarioId = _userManager.GetUserId(User);
        var persona = await _context.Personas.AsNoTracking()
            .Where(p => p.PersonaId == clienteId.Value)
            .Select(p => new { p.Nombre, p.PrimerApellido })
            .FirstOrDefaultAsync();

        var hoy = DateTime.Today;
        var inicioMes = new DateTime(hoy.Year, hoy.Month, 1);
        var inicioMesSiguiente = inicioMes.AddMonths(1);
        var ahora = DateTime.Now;

        var membresia = await _context.ClienteMembresias.AsNoTracking()
            .Where(m => m.IdCliente == clienteId.Value)
            .OrderByDescending(m => m.EstadoMembresia.NombreEstado == "Activa")
            .ThenByDescending(m => m.FechaVencimiento)
            .Select(m => new
            {
                Nombre = m.TipoMembresia.NombreMembresia,
                Estado = m.EstadoMembresia.NombreEstado,
                m.FechaVencimiento
            })
            .FirstOrDefaultAsync();

        var inscripcionesMes = await _context.InscripcionesActividad.AsNoTracking()
            .CountAsync(i => i.ClienteId == clienteId.Value &&
                i.FechaInscripcion >= inicioMes && i.FechaInscripcion < inicioMesSiguiente);

        var proximas = await _context.InscripcionesActividad.AsNoTracking()
            .Where(i => i.ClienteId == clienteId.Value && !i.Estado.EsEstadoFinal &&
                        i.Sesion.FechaHoraInicio >= ahora && i.Sesion.Actividad.Activo &&
                        !i.Sesion.Estado.EsEstadoFinal)
            .OrderBy(i => i.Sesion.FechaHoraInicio)
            .Take(5)
            .Select(i => new ActividadDashboardViewModel
            {
                Nombre = i.Sesion.Actividad.Nombre,
                Inicio = i.Sesion.FechaHoraInicio,
                Fin = i.Sesion.FechaHoraFin,
                Estado = i.Estado.Nombre
            })
            .ToListAsync();

        var cantidadRegistros = await _context.RegistrosProgresoFisico
            .CountAsync(r => r.ClienteId == clienteId.Value);

        var modelo = new ClienteDashboardViewModel
        {
            NombreCliente = string.Join(" ", new[] { persona?.Nombre, persona?.PrimerApellido }
                .Where(x => !string.IsNullOrWhiteSpace(x))),
            NombreMembresia = membresia?.Nombre,
            EstadoMembresia = membresia?.Estado,
            FechaVencimientoMembresia = membresia?.FechaVencimiento,
            InscripcionesMes = inscripcionesMes,
            ProximasActividades = proximas,
            ProximasActividadesCount = proximas.Count,
            RegistrosProgreso = cantidadRegistros
        };

        if (string.IsNullOrWhiteSpace(modelo.NombreCliente)) modelo.NombreCliente = "Cliente";
        return View(modelo);
    }

    [Authorize(Roles = "Cliente")]
    [HttpGet]
    public async Task<IActionResult> Progreso()
    {
        var clienteId = await ObtenerClienteActivoIdAsync();
        if (clienteId == null) return NotFound("No se encontró un perfil de cliente activo para esta cuenta.");

        var tipos = await _context.TiposMedicionFisica.AsNoTracking()
            .Where(t => t.Activo).OrderBy(t => t.Nombre)
            .Select(t => new MedicionDisponibleViewModel { Id = t.TipoMedicionFisicaId, Nombre = t.Nombre, Unidad = t.UnidadMedida })
            .ToListAsync();

        var registros = await _context.RegistrosProgresoFisico.AsNoTracking()
            .Where(r => r.ClienteId == clienteId.Value)
            .Include(r => r.Detalles).ThenInclude(d => d.TipoMedicion)
            .OrderByDescending(r => r.FechaRegistro)
            .Take(30)
            .ToListAsync();

        var metas = await _context.MetasFisicas.AsNoTracking()
            .Where(m => m.ClienteId == clienteId.Value)
            .Include(m => m.TipoMedicion)
            .Include(m => m.Estado)
            .OrderByDescending(m => m.FechaCreacion)
            .ToListAsync();

        var historial = registros.Select(r => new RegistroProgresoViewModel
        {
            Id = r.RegistroProgresoFisicoId,
            Fecha = r.FechaRegistro,
            Observacion = r.Observacion,
            Detalles = r.Detalles.OrderBy(d => d.TipoMedicion.Nombre).Select(d => new DetalleProgresoViewModel
            {
                Tipo = d.TipoMedicion.Nombre,
                Unidad = d.TipoMedicion.UnidadMedida,
                Valor = d.Valor
            }).ToList()
        }).ToList();

        var ultimasMediciones = registros
            .SelectMany(r => r.Detalles.Select(d => new { Registro = r, Detalle = d }))
            .GroupBy(x => x.Detalle.TipoMedicionFisicaId)
            .Select(g =>
            {
                var ordenados = g.OrderByDescending(x => x.Registro.FechaRegistro).ToList();
                var actual = ordenados[0];
                var anterior = ordenados.Skip(1).FirstOrDefault();
                var diferencia = anterior == null ? (decimal?)null : actual.Detalle.Valor - anterior.Detalle.Valor;
                return new MedicionActualViewModel
                {
                    TipoId = actual.Detalle.TipoMedicionFisicaId,
                    Nombre = actual.Detalle.TipoMedicion.Nombre,
                    Unidad = actual.Detalle.TipoMedicion.UnidadMedida,
                    Valor = actual.Detalle.Valor,
                    Diferencia = diferencia,
                    Tendencia = diferencia == null ? null : diferencia > 0 ? "Subió" : diferencia < 0 ? "Bajó" : "Sin cambio"
                };
            })
            .OrderBy(x => x.Nombre)
            .ToList();

        var modelo = new ProgresoClienteViewModel
        {
            TiposMedicion = tipos,
            Historial = historial,
            UltimasMediciones = ultimasMediciones,
            FechaUltimoRegistro = registros.FirstOrDefault()?.FechaRegistro,
            Metas = metas.Select(m => new MetaFisicaViewModel
            {
                Id = m.MetaFisicaId,
                Tipo = m.TipoMedicion.Nombre,
                Unidad = m.TipoMedicion.UnidadMedida,
                Objetivo = m.ValorObjetivo,
                Estado = m.Estado.Nombre,
                Inicio = m.FechaInicio,
                FechaObjetivo = m.FechaObjetivo,
                Observacion = m.Observacion,
                ValorActual = ultimasMediciones.FirstOrDefault(x => x.TipoId == m.TipoMedicionFisicaId)?.Valor
            }).ToList()
        };

        return View(modelo);
    }

    [Authorize(Roles = "Cliente")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarProgreso(RegistrarProgresoViewModel modelo)
    {
        var clienteId = await ObtenerClienteActivoIdAsync();
        if (clienteId == null) return NotFound("No se encontró un perfil de cliente activo para esta cuenta.");

        var mediciones = modelo.Mediciones
            .Where(x => x.Valor.HasValue)
            .GroupBy(x => x.TipoMedicionFisicaId)
            .Select(g => g.First())
            .ToList();

        if (mediciones.Count == 0 || mediciones.Any(x => x.Valor.HasValue && x.Valor.Value <= 0))
        {
            TempData["ProgresoError"] = "Ingresá al menos una medición con un valor mayor que cero.";
            return RedirectToAction(nameof(Progreso));
        }

        var ids = mediciones.Select(x => x.TipoMedicionFisicaId).ToList();
        var tiposValidos = await _context.TiposMedicionFisica
            .Where(t => t.Activo && ids.Contains(t.TipoMedicionFisicaId))
            .Select(t => t.TipoMedicionFisicaId).ToListAsync();
        if (tiposValidos.Count != ids.Count)
        {
            TempData["ProgresoError"] = "Una de las mediciones seleccionadas no está disponible.";
            return RedirectToAction(nameof(Progreso));
        }

        var registro = new RegistroProgresoFisico
        {
            ClienteId = clienteId.Value,
            FechaRegistro = DateTime.UtcNow,
            UsuarioId = _userManager.GetUserId(User),
            Observacion = string.IsNullOrWhiteSpace(modelo.Observacion) ? null : modelo.Observacion.Trim(),
            Detalles = mediciones.Select(m => new DetalleProgresoFisico
            {
                TipoMedicionFisicaId = m.TipoMedicionFisicaId,
                Valor = m.Valor!.Value
            }).ToList()
        };

        _context.RegistrosProgresoFisico.Add(registro);
        await _context.SaveChangesAsync();
        TempData["ProgresoOk"] = "Tu evaluación física se guardó correctamente.";
        return RedirectToAction(nameof(Progreso));
    }

    [Authorize(Roles = "Cliente")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearMetaFisica(CrearMetaFisicaViewModel modelo)
    {
        var clienteId = await ObtenerClienteActivoIdAsync();
        if (clienteId == null) return NotFound("No se encontró un perfil de cliente activo para esta cuenta.");

        if (modelo.FechaObjetivo.HasValue && modelo.FechaObjetivo.Value.Date < modelo.FechaInicio.Date)
            ModelState.AddModelError(nameof(modelo.FechaObjetivo), "La fecha objetivo no puede ser anterior al inicio.");

        var tipoValido = await _context.TiposMedicionFisica.AnyAsync(t => t.TipoMedicionFisicaId == modelo.TipoMedicionFisicaId && t.Activo);
        if (!tipoValido) ModelState.AddModelError(nameof(modelo.TipoMedicionFisicaId), "Seleccioná un tipo de medición válido.");
        if (!ModelState.IsValid)
        {
            TempData["ProgresoError"] = "Revisá los datos de la meta e intentá nuevamente.";
            return RedirectToAction(nameof(Progreso));
        }

        var estadoActivo = await _context.EstadosMetaFisica.FirstOrDefaultAsync(e => e.Codigo == "ACTIVA" && e.Activo);
        if (estadoActivo == null)
        {
            TempData["ProgresoError"] = "No se encontró el estado ACTIVA en el catálogo de metas.";
            return RedirectToAction(nameof(Progreso));
        }

        _context.MetasFisicas.Add(new MetaFisica
        {
            ClienteId = clienteId.Value,
            TipoMedicionFisicaId = modelo.TipoMedicionFisicaId,
            EstadoMetaFisicaId = estadoActivo.EstadoMetaFisicaId,
            ValorObjetivo = modelo.ValorObjetivo,
            FechaInicio = modelo.FechaInicio.Date,
            FechaObjetivo = modelo.FechaObjetivo?.Date,
            UsuarioId = _userManager.GetUserId(User),
            Observacion = string.IsNullOrWhiteSpace(modelo.Observacion) ? null : modelo.Observacion.Trim()
        });
        await _context.SaveChangesAsync();
        TempData["ProgresoOk"] = "Tu meta física se creó correctamente.";
        return RedirectToAction(nameof(Progreso));
    }
}
