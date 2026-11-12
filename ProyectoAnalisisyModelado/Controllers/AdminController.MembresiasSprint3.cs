using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoAnalisisyModelado.Models;
using ProyectoAnalisisyModelado.ViewModels;
namespace ProyectoAnalisisyModelado.Controllers;

public partial class AdminController
{
	[HttpGet]
	public async Task<IActionResult> Membresia()
	{
		var modelo = new MembresiasSprint3ViewModel
		{
			Planes = await _context.TiposMembresia.AsNoTracking()
				.OrderBy(p => p.Precio).ToListAsync()
		};
		return View(modelo);
	}

	[HttpPost, ValidateAntiForgeryToken]
	public async Task<IActionResult> GuardarPlan(int id, string nombre, string? descripcion, decimal precio, int duracionDias)
	{
		if (!ModelState.IsValid || string.IsNullOrWhiteSpace(nombre) || nombre.Trim().Length > 100 || precio < 0 || precio > 100000000 || duracionDias < 1 || duracionDias > 3650
			|| (descripcion?.Length ?? 0) > 500)
		{
			TempData["ErrorMembresia"] = "Revisá el nombre, descripción, precio y duración (entre 1 y 3650 días).";
			return RedirectToAction(nameof(Membresia));
		}
		TipoMembresia? plan;
		if (id == 0)
		{
			plan = new TipoMembresia();
			_context.TiposMembresia.Add(plan);
		}
		else
		{
			plan = await _context.TiposMembresia.FindAsync(id);
			if (plan == null) return NotFound();
		}
		plan.NombreMembresia = nombre.Trim();
		plan.DescripcionMembresia = descripcion?.Trim();
		plan.Precio = precio;
		plan.DuracionDias = checked((short)duracionDias);
		await _context.SaveChangesAsync();
		TempData["OkMembresia"] = "Plan guardado correctamente.";
		return RedirectToAction(nameof(Membresia));
	}

	private async Task CargarMembresiaClienteAsync(EditarUsuarioAdminViewModel modelo, int clienteId)
	{
		var membresia = await _context.ClienteMembresias.AsNoTracking()
			.Where(m => m.IdCliente == clienteId)
			.OrderByDescending(m => m.FechaInicio)
			.ThenByDescending(m => m.IdClienteMembresia)
			.Select(m => new
			{
				Plan = m.TipoMembresia.NombreMembresia,
				Estado = m.EstadoMembresia.NombreEstado,
				Vencimiento = m.FechaVencimiento
			}).FirstOrDefaultAsync();

		modelo.PlanMembresia = membresia?.Plan;
		modelo.EstadoMembresia = membresia?.Estado;
		modelo.VencimientoMembresia = membresia?.Vencimiento;
	}
}
